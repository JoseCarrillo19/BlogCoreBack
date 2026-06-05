using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogCoreBack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPlatformFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsDestacado",
                table: "Publicaciones",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TiempoLecturaMinutos",
                table: "Publicaciones",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CupoMaximo",
                table: "Eventos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ubicacion",
                table: "Eventos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Aprobado",
                table: "Comentarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "AprobadoPorUsuarioId",
                table: "Comentarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaAprobacion",
                table: "Comentarios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Etiquetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiquetas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventoAsistencias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoAsistencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventoAsistencias_Eventos_EventoId",
                        column: x => x.EventoId,
                        principalTable: "Eventos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventoAsistencias_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RegistrosAuditoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Entidad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntidadId = table.Column<int>(type: "int", nullable: false),
                    Accion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: true),
                    UsuarioNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosAuditoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PublicacionEtiquetas",
                columns: table => new
                {
                    PublicacionId = table.Column<int>(type: "int", nullable: false),
                    EtiquetaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicacionEtiquetas", x => new { x.PublicacionId, x.EtiquetaId });
                    table.ForeignKey(
                        name: "FK_PublicacionEtiquetas_Etiquetas_EtiquetaId",
                        column: x => x.EtiquetaId,
                        principalTable: "Etiquetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicacionEtiquetas_Publicaciones_PublicacionId",
                        column: x => x.PublicacionId,
                        principalTable: "Publicaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventoAsistencias_EventoId_UsuarioId",
                table: "EventoAsistencias",
                columns: new[] { "EventoId", "UsuarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EventoAsistencias_UsuarioId",
                table: "EventoAsistencias",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_PublicacionEtiquetas_EtiquetaId",
                table: "PublicacionEtiquetas",
                column: "EtiquetaId");

            migrationBuilder.Sql("UPDATE Comentarios SET Aprobado = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventoAsistencias");

            migrationBuilder.DropTable(
                name: "PublicacionEtiquetas");

            migrationBuilder.DropTable(
                name: "RegistrosAuditoria");

            migrationBuilder.DropTable(
                name: "Etiquetas");

            migrationBuilder.DropColumn(
                name: "EsDestacado",
                table: "Publicaciones");

            migrationBuilder.DropColumn(
                name: "TiempoLecturaMinutos",
                table: "Publicaciones");

            migrationBuilder.DropColumn(
                name: "CupoMaximo",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "Ubicacion",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "Aprobado",
                table: "Comentarios");

            migrationBuilder.DropColumn(
                name: "AprobadoPorUsuarioId",
                table: "Comentarios");

            migrationBuilder.DropColumn(
                name: "FechaAprobacion",
                table: "Comentarios");
        }
    }
}
