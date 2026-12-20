# Troubleshoot Podman SQL Server connectivity

This guide covers the TaskFlow API container connecting to SQL Server running on the Windows host. It describes an issue observed with Podman on WSL; `host.containers.internal` can resolve differently with other Podman versions or network providers, so verify it rather than assuming it is always wrong.

## Symptoms

- The Compose service reports that it started, but `taskflow-api-service` exits.
- `podman logs taskflow-api-service` reports a SQL Server network/instance connection error.
- The stack trace points to `Database.MigrateAsync()` during API startup.

The Compose stack contains only the API. SQL Server is external and must be reachable from the container.

## Diagnose the connection

1. Check the container logs and configured service:

   ```powershell
   podman compose ps -a
   podman logs --tail 100 taskflow-api-service
   ```

   Do not paste or share the full connection string or `.env` contents.

2. Verify SQL Server is listening on the Windows host:

   ```powershell
   Test-NetConnection localhost -Port 1433
   Get-NetTCPConnection -LocalPort 1433 -State Listen |
       Select-Object LocalAddress, LocalPort
   ```

   If there is no listener, enable SQL Server TCP/IP, confirm its port, and start the SQL Server service.

3. Check how the container resolves and reaches the configured host alias:

   ```powershell
   podman run --rm --entrypoint /bin/sh taskflow-api:latest -c 'getent hosts host.containers.internal'
   podman run --rm --entrypoint /bin/bash taskflow-api:latest -c "timeout 5 bash -c 'echo > /dev/tcp/host.containers.internal/1433' && echo TCP_OK || echo TCP_FAILED"
   ```

   `TCP_FAILED` means the address resolved by that alias is not accepting the SQL connection from the container. A successful `Test-NetConnection localhost -Port 1433` on Windows does not prove that the container can reach that same service.

## Find a reachable Windows host address

For Podman running in WSL, inspect the Podman machine's route:

```powershell
podman machine ssh podman-machine-default "ip -4 route"
```

Find the Windows-side WSL interface address:

```powershell
Get-NetIPAddress -AddressFamily IPv4 |
    Where-Object { $_.InterfaceAlias -match 'WSL|vEthernet' -and $_.IPAddress -notlike '127.*' } |
    Select-Object InterfaceAlias, IPAddress
```

In the observed setup, the Podman machine's default route and the Windows `vEthernet (WSL)` address were both `172.22.96.1`. The container resolved `host.containers.internal` to `10.88.0.1`, where TCP port 1433 refused the connection; `172.22.96.1:1433` was reachable from the container.

Test the current host address from a temporary container, replacing the example IP with the address found above:

```powershell
podman run --rm --entrypoint /bin/bash taskflow-api:latest -c "timeout 5 bash -c 'echo > /dev/tcp/172.22.96.1/1433' && echo TCP_OK || echo TCP_FAILED"
```

## Automatically configure the host for Podman on Windows

For the Windows/WSL setup, use the project launcher instead of hard-coding the discovered IP in `.env`:

```powershell
.\scripts\start-podman.ps1
```

The script reads the connection string from the ignored `.env`, discovers the current default gateway of `podman-machine-default`, substitutes that address for the SQL Server host in the process environment, then runs `podman compose up -d --build`. It does not print the connection string or modify `.env`. On the first run it creates `.env` from `.env.example` and stops so you can set your SQL Server credentials. The SQL Server database and login still need to be provisioned and reachable.

## Apply the local fix

If you prefer to run Compose manually, and the discovered host address succeeds from the container, change only the `Server` value in the ignored `.env` file:

```text
TASKFLOW_CONNECTION_STRING="Server=<windows-wsl-host-ip>,1433;Database=task_flow_db;User Id=<user>;Password=<password>;Encrypt=false;TrustServerCertificate=true"
```

Keep the rest of the connection string unchanged, and never commit `.env` or put credentials in this guide. Do not copy `172.22.96.1` blindly: WSL network addresses can change after a restart. Re-run the discovery and TCP tests if the container later loses connectivity.

Recreate and verify the API container:

```powershell
podman compose up -d --build
podman ps --filter name=taskflow-api-service
podman logs --tail 50 taskflow-api-service
Invoke-WebRequest -UseBasicParsing -Uri http://localhost:8080/openapi/v1.json
Invoke-WebRequest -UseBasicParsing -Uri http://localhost:8080/scalar/v1
```

The API should remain running and both HTTP endpoints should return status 200. Startup logs should show EF Core applying any pending migrations or reporting that the database is already up to date.

If the direct host address also fails, check SQL Server's TCP/IP listener and Windows Firewall. Allow inbound TCP only from the required Podman/WSL network; do not disable the firewall as a troubleshooting shortcut.
