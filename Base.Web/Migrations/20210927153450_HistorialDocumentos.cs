using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Base.Web.Migrations
{
    public partial class HistorialDocumentos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HistorialDocumento",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Numero = table.Column<int>(nullable: false),
                    Asunto = table.Column<string>(maxLength: 350, nullable: true),
                    FechaDocumento = table.Column<DateTime>(nullable: true),
                    RemitenteId = table.Column<Guid>(nullable: false),
                    Anexo = table.Column<string>(maxLength: 400, nullable: true),
                    RemitenteAnexoId = table.Column<Guid>(nullable: false),
                    FechaAnexo = table.Column<DateTime>(nullable: true),
                    Observacion = table.Column<string>(maxLength: 500, nullable: true),
                    Notas = table.Column<string>(maxLength: 400, nullable: true),
                    Estado = table.Column<bool>(nullable: false),
                    DocumentoId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialDocumento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialDocumento_Documentos_DocumentoId",
                        column: x => x.DocumentoId,
                        principalTable: "Documentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistorialDocumento_DocumentoId",
                table: "HistorialDocumento",
                column: "DocumentoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistorialDocumento");
        }
    }
}
