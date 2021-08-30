using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Base.Web.Migrations
{
    public partial class Documentos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Documentos",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Numero = table.Column<int>(nullable: false),
                    Asunto = table.Column<string>(maxLength: 350, nullable: true),
                    FechaDocumento = table.Column<DateTime>(nullable: true),
                    RemitenteId = table.Column<Guid>(nullable: false),
                    Anexo = table.Column<string>(maxLength: 400, nullable: true),
                    FechaAnexo = table.Column<DateTime>(nullable: true),
                    Observacion = table.Column<string>(maxLength: 500, nullable: true),
                    Notas = table.Column<string>(maxLength: 400, nullable: true),
                    Estado = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documentos", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Documentos");
        }
    }
}
