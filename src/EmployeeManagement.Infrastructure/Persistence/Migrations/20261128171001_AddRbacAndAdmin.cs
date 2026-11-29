using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRbacAndAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "AppUsers",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AppUsers",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql("UPDATE [AppUsers] SET [DisplayName] = [Username] WHERE [DisplayName] = '';");
            migrationBuilder.Sql("UPDATE [AppUsers] SET [IsActive] = 1;");

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Module = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserActivityLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Details = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivityLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserActivityLogs_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Pages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Route = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pages_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "UX_Modules_Code",
                table: "Modules",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pages_ModuleId",
                table: "Pages",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "UX_Pages_Code",
                table: "Pages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Permissions_Code",
                table: "Permissions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "UX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_CreatedAtUtc",
                table: "UserActivityLogs",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_UserId",
                table: "UserActivityLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.Sql(@"
DECLARE @now datetime2 = SYSUTCDATETIME();
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Name] = 'HR')
    INSERT INTO [Roles] ([Name],[Description],[IsSystem],[CreatedAtUtc],[UpdatedAtUtc]) VALUES ('HR','Human resources administrator',1,@now,@now);
IF NOT EXISTS (SELECT 1 FROM [Roles] WHERE [Name] = 'Employee')
    INSERT INTO [Roles] ([Name],[Description],[IsSystem],[CreatedAtUtc],[UpdatedAtUtc]) VALUES ('Employee','Regular employee',1,@now,@now);

IF NOT EXISTS (SELECT 1 FROM [Permissions] WHERE [Code]='employees.read')
INSERT INTO [Permissions] ([Code],[Name],[Description],[Module],[CreatedAtUtc]) VALUES
('employees.read','Read employees','View employee list and details','Employees',@now),
('employees.write','Manage employees','Create, update and delete employees','Employees',@now),
('payroll.read','Read payroll','View payslips','Payroll',@now),
('users.read','Read users','View users and roles','Admin',@now),
('users.write','Manage users','Create and update users and role assignments','Admin',@now),
('roles.read','Read roles','View roles and permissions','Admin',@now),
('activity.read','Read activity logs','View user activity logs','Admin',@now);

DECLARE @hrId int = (SELECT TOP 1 [Id] FROM [Roles] WHERE [Name]='HR');
DECLARE @empRoleId int = (SELECT TOP 1 [Id] FROM [Roles] WHERE [Name]='Employee');
INSERT INTO [RolePermissions] ([RoleId],[PermissionId])
SELECT @hrId, p.[Id] FROM [Permissions] p
WHERE NOT EXISTS (SELECT 1 FROM [RolePermissions] rp WHERE rp.[RoleId]=@hrId AND rp.[PermissionId]=p.[Id]);
INSERT INTO [RolePermissions] ([RoleId],[PermissionId])
SELECT @empRoleId, p.[Id] FROM [Permissions] p WHERE p.[Code]='payroll.read'
AND NOT EXISTS (SELECT 1 FROM [RolePermissions] rp WHERE rp.[RoleId]=@empRoleId AND rp.[PermissionId]=p.[Id]);

IF NOT EXISTS (SELECT 1 FROM [Modules] WHERE [Code]='admin')
    INSERT INTO [Modules] ([Code],[Name],[Description]) VALUES ('admin','Administration','User and access management');
IF NOT EXISTS (SELECT 1 FROM [Modules] WHERE [Code]='hr')
    INSERT INTO [Modules] ([Code],[Name],[Description]) VALUES ('hr','HR','Employee and payroll management');

DECLARE @adminModuleId int = (SELECT TOP 1 [Id] FROM [Modules] WHERE [Code]='admin');
DECLARE @hrModuleId int = (SELECT TOP 1 [Id] FROM [Modules] WHERE [Code]='hr');
IF NOT EXISTS (SELECT 1 FROM [Pages] WHERE [Code]='admin.users')
INSERT INTO [Pages] ([ModuleId],[Code],[Name],[Route]) VALUES
(@adminModuleId,'admin.users','User Management','/admin/users'),
(@adminModuleId,'admin.roles','Roles & Permissions','/admin/roles'),
(@adminModuleId,'admin.activity','Activity Log','/admin/activity'),
(@hrModuleId,'hr.employees','Employees','/employees'),
(@hrModuleId,'hr.payroll','Payroll','/payroll');

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'Role' AND Object_ID = Object_ID(N'AppUsers'))
BEGIN
    EXEC sp_executesql N'
        INSERT INTO [UserRoles] ([UserId],[RoleId])
        SELECT u.[Id], r.[Id]
        FROM [AppUsers] u
        JOIN [Roles] r ON r.[Name] = u.[Role]
        WHERE NOT EXISTS (SELECT 1 FROM [UserRoles] ur WHERE ur.[UserId]=u.[Id] AND ur.[RoleId]=r.[Id]);
    ';
END

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'Role' AND Object_ID = Object_ID(N'AppUsers'))
BEGIN
    DECLARE @dropSql nvarchar(max) = N'';
    SELECT @dropSql = @dropSql + N'ALTER TABLE [AppUsers] DROP CONSTRAINT [' + dc.name + N'];'
    FROM (
        SELECT DISTINCT dc.name
        FROM sys.check_constraints dc
        WHERE dc.parent_object_id = OBJECT_ID(N'AppUsers') AND dc.definition LIKE '%Role%'
    ) dc;
    IF (@dropSql <> N'') EXEC sp_executesql @dropSql;

    SET @dropSql = N'';
    SELECT @dropSql = @dropSql + N'ALTER TABLE [AppUsers] DROP CONSTRAINT [' + dc.name + N'];'
    FROM sys.default_constraints dc
    JOIN sys.columns c ON c.default_object_id = dc.object_id
    WHERE dc.parent_object_id = OBJECT_ID(N'AppUsers') AND c.name = 'Role';
    IF (@dropSql <> N'') EXEC sp_executesql @dropSql;

    EXEC(N'ALTER TABLE [AppUsers] DROP COLUMN [Role]');
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pages");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "UserActivityLogs");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "AppUsers");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AppUsers");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "AppUsers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AppUsers_EmployeeId_Role",
                table: "AppUsers",
                sql: "([Role] = 'HR' AND [EmployeeId] IS NULL) OR ([Role] = 'Employee' AND [EmployeeId] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_AppUsers_Status_Role",
                table: "AppUsers",
                sql: "[Role] IN ('HR', 'Employee')");
        }
    }
}
