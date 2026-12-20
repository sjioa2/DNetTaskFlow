using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "task_flow");

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[task_flow].[users]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [task_flow].[users] (
                        [id] uniqueidentifier NOT NULL CONSTRAINT [PK_users] PRIMARY KEY,
                        [email] nvarchar(320) NOT NULL,
                        [display_name] nvarchar(100) NOT NULL,
                        [password_hash] nvarchar(512) NOT NULL,
                        [role] int NOT NULL,
                        [status] int NOT NULL,
                        [time_zone] nvarchar(100) NOT NULL CONSTRAINT [DF_users_time_zone] DEFAULT (N'UTC'),
                        [locale] nvarchar(35) NOT NULL CONSTRAINT [DF_users_locale] DEFAULT (N'en-US'),
                        [theme] nvarchar(35) NOT NULL CONSTRAINT [DF_users_theme] DEFAULT (N'system'),
                        [email_notifications_enabled] bit NOT NULL CONSTRAINT [DF_users_email_notifications] DEFAULT (1),
                        [push_notifications_enabled] bit NOT NULL CONSTRAINT [DF_users_push_notifications] DEFAULT (1),
                        [created_at] datetimeoffset(7) NOT NULL,
                        [updated_at] datetimeoffset(7) NOT NULL,
                        CONSTRAINT [UQ_users_email] UNIQUE ([email])
                    );
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // This baseline can be applied to an existing table, so rollback must preserve its data.
        }
    }
}
