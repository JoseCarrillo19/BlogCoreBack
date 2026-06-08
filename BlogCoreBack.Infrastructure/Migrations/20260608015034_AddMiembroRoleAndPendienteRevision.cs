using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlogCoreBack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMiembroRoleAndPendienteRevision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH('Usuarios', 'PendienteRevision') IS NULL
                    ALTER TABLE [Usuarios] ADD [PendienteRevision] bit NOT NULL CONSTRAINT [DF_Usuarios_PendienteRevision] DEFAULT CAST(0 AS bit);
                """);

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM Roles WHERE LOWER(Nombre) = N'miembro')
                    INSERT INTO Roles (Nombre) VALUES (N'miembro');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF COL_LENGTH('Usuarios', 'PendienteRevision') IS NOT NULL
                BEGIN
                    DECLARE @constraint nvarchar(200);
                    SELECT @constraint = dc.name
                    FROM sys.default_constraints dc
                    INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
                    WHERE dc.parent_object_id = OBJECT_ID('Usuarios') AND c.name = 'PendienteRevision';
                    IF @constraint IS NOT NULL EXEC('ALTER TABLE [Usuarios] DROP CONSTRAINT [' + @constraint + ']');
                    ALTER TABLE [Usuarios] DROP COLUMN [PendienteRevision];
                END
                """);
        }
    }
}
