using System;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogCoreBack.Infrastructure.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260604120000_AddCursoLeccionesCompletadas")]
    public partial class AddCursoLeccionesCompletadas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CursoLeccionesCompletadas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    CursoId = table.Column<int>(type: "int", nullable: false),
                    LeccionId = table.Column<int>(type: "int", nullable: false),
                    FechaCompletada = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CursoLeccionesCompletadas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CursoLeccionesCompletadas_UsuarioId_CursoId_LeccionId",
                table: "CursoLeccionesCompletadas",
                columns: new[] { "UsuarioId", "CursoId", "LeccionId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CursoLeccionesCompletadas");
        }
    }
}
