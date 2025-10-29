using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Base.Web.Migrations
{
    public partial class ActualizacionDocumento : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AsuntoEnvio",
                table: "Documentos",
                maxLength: 350,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Condicion",
                table: "Documentos",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentoEscanedo",
                table: "Documentos",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EnviadoId",
                table: "Documentos",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEnvio",
                table: "Documentos",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroEnvio",
                table: "Documentos",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoDocumento",
                table: "Documentos",
                maxLength: 80,
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AsuntoEnvio",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "Condicion",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "DocumentoEscanedo",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "EnviadoId",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "FechaEnvio",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "NumeroEnvio",
                table: "Documentos");

            migrationBuilder.DropColumn(
                name: "TipoDocumento",
                table: "Documentos");
        }
    }
}
