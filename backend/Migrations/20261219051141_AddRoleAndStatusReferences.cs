using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261219051141_AddRoleAndStatusReferences : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "roles",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_roles", x => x.id));

        migrationBuilder.CreateTable(
            name: "statuses",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_statuses", x => x.id));

        migrationBuilder.CreateIndex(
            name: "ix_roles_code",
            table: "roles",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_statuses_code",
            table: "statuses",
            column: "code",
            unique: true);

        migrationBuilder.Sql("""
            INSERT INTO roles (code, name) VALUES
                ('Reader', 'Читатель'),
                ('Librarian', 'Библиотекарь'),
                ('Manager', 'Заведующий');
            """);

        migrationBuilder.Sql("""
            INSERT INTO statuses (code, name) VALUES
                ('New', 'Новая'),
                ('InProgress', 'В работе'),
                ('Closed', 'Закрыта'),
                ('Cancelled', 'Отменена');
            """);

        migrationBuilder.AddColumn<int>(
            name: "role_id",
            table: "users",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "status_id",
            table: "book_requests",
            type: "integer",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE users
            SET role_id = roles.id
            FROM roles
            WHERE roles.code = users.role;
            """);

        migrationBuilder.Sql("""
            UPDATE book_requests
            SET status_id = statuses.id
            FROM statuses
            WHERE statuses.code = book_requests.status;
            """);

        migrationBuilder.AlterColumn<int>(
            name: "role_id",
            table: "users",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.AlterColumn<int>(
            name: "status_id",
            table: "book_requests",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "fk_users_roles_role_id",
            table: "users",
            column: "role_id",
            principalTable: "roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "fk_book_requests_statuses_status_id",
            table: "book_requests",
            column: "status_id",
            principalTable: "statuses",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.CreateIndex(
            name: "ix_users_role_id",
            table: "users",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_book_requests_status_id",
            table: "book_requests",
            column: "status_id");

        migrationBuilder.DropCheckConstraint(
            name: "CK_book_requests_status",
            table: "book_requests");

        migrationBuilder.DropColumn(
            name: "role",
            table: "users");

        migrationBuilder.DropColumn(
            name: "status",
            table: "book_requests");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "role",
            table: "users",
            type: "character varying(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "status",
            table: "book_requests",
            type: "character varying(50)",
            maxLength: 50,
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE users
            SET role = roles.code
            FROM roles
            WHERE roles.id = users.role_id;
            """);

        migrationBuilder.Sql("""
            UPDATE book_requests
            SET status = statuses.code
            FROM statuses
            WHERE statuses.id = book_requests.status_id;
            """);

        migrationBuilder.AlterColumn<string>(
            name: "role",
            table: "users",
            type: "character varying(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(50)",
            oldMaxLength: 50,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "status",
            table: "book_requests",
            type: "character varying(50)",
            maxLength: 50,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(50)",
            oldMaxLength: 50,
            oldNullable: true);

        migrationBuilder.DropForeignKey(
            name: "fk_users_roles_role_id",
            table: "users");

        migrationBuilder.DropForeignKey(
            name: "fk_book_requests_statuses_status_id",
            table: "book_requests");

        migrationBuilder.DropIndex(
            name: "ix_users_role_id",
            table: "users");

        migrationBuilder.DropIndex(
            name: "ix_book_requests_status_id",
            table: "book_requests");

        migrationBuilder.DropColumn(
            name: "role_id",
            table: "users");

        migrationBuilder.DropColumn(
            name: "status_id",
            table: "book_requests");

        migrationBuilder.DropTable(name: "roles");
        migrationBuilder.DropTable(name: "statuses");

        migrationBuilder.AddCheckConstraint(
            name: "CK_book_requests_status",
            table: "book_requests",
            sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
    }
}
