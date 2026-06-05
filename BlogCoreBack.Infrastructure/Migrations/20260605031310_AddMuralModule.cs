using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogCoreBack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMuralModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MuralPublicaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Contenido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Aprobado = table.Column<bool>(type: "bit", nullable: false),
                    Rechazado = table.Column<bool>(type: "bit", nullable: false),
                    FechaAprobacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AprobadoPorUsuarioId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuralPublicaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MuralPublicaciones_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MuralComentarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Contenido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MuralPublicacionId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MuralComentarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MuralComentarios_MuralPublicaciones_MuralPublicacionId",
                        column: x => x.MuralPublicacionId,
                        principalTable: "MuralPublicaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MuralComentarios_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MuralComentarios_MuralPublicacionId",
                table: "MuralComentarios",
                column: "MuralPublicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_MuralComentarios_UsuarioId",
                table: "MuralComentarios",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_MuralPublicaciones_UsuarioId",
                table: "MuralPublicaciones",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "MuralComentarios");
            migrationBuilder.DropTable(name: "MuralPublicaciones");
        }
    }
}
