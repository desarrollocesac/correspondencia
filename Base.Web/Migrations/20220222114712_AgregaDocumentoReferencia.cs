using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Base.Web.Migrations
{
    public partial class AgregaDocumentoReferencia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Asunto",
                table: "Documentos",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(1200) CHARACTER SET utf8mb4",
                oldMaxLength: 1200,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DocumentoReferenciaId",
                table: "Documentos",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentoReferenciaId",
                table: "Documentos");

            migrationBuilder.AlterColumn<string>(
                name: "Asunto",
                table: "Documentos",
                type: "varchar(1200) CHARACTER SET utf8mb4",
                maxLength: 1200,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
