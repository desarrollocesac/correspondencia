using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Base.Web.Migrations
{
    public partial class ActualizacionDocumento2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "TipoDocumentoId",
                table: "Documentos",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "TipoDocumentoId",
                table: "Documentos",
                type: "char(36)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);
        }
    }
}
