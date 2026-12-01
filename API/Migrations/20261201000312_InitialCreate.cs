using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chamados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Descricao = table.Column<string>(type: "TEXT", nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chamados", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Chamados",
                columns: new[] { "Id", "CriadoEm", "Descricao", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 7, 21, 3, 11, 860, DateTimeKind.Local).AddTicks(3434), "Formatar computador", "Aberto" },
                    { 2, new DateTime(2026, 12, 3, 21, 3, 11, 860, DateTimeKind.Local).AddTicks(3442), "Trocar tinta da impressora", "Aberto" },
                    { 3, new DateTime(2026, 12, 14, 21, 3, 11, 860, DateTimeKind.Local).AddTicks(3443), "Trocar teclado", "Aberto" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Chamados");
        }
    }
}
