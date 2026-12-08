using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261208165843_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "books",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                author = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                isbn = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                year = table.Column<int>(type: "integer", nullable: false),
                genre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                total_copies = table.Column<int>(type: "integer", nullable: false),
                available_copies = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_books", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                login = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "book_requests",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                book_id = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                assignee_user_id = table.Column<int>(type: "integer", nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_book_requests", x => x.id);
                table.ForeignKey(
                    name: "fk_book_requests_books_book_id",
                    column: x => x.book_id,
                    principalTable: "books",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_book_requests_users_assignee_user_id",
                    column: x => x.assignee_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "fk_book_requests_users_created_by_user_id",
                    column: x => x.created_by_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_book_requests_assignee_user_id",
            table: "book_requests",
            column: "assignee_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_book_requests_book_id",
            table: "book_requests",
            column: "book_id");

        migrationBuilder.CreateIndex(
            name: "ix_book_requests_created_by_user_id",
            table: "book_requests",
            column: "created_by_user_id");

        migrationBuilder.CreateIndex(
            name: "ix_book_requests_number",
            table: "book_requests",
            column: "number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_books_isbn",
            table: "books",
            column: "isbn",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_login",
            table: "users",
            column: "login",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "book_requests");

        migrationBuilder.DropTable(
            name: "books");

        migrationBuilder.DropTable(
            name: "users");
    }
}
