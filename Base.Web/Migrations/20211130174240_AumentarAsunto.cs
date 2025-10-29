using Microsoft.EntityFrameworkCore.Migrations;

namespace Base.Web.Migrations
{
    public partial class AumentarAsunto : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Asunto",
                table: "Documentos",
                maxLength: 1200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(350) CHARACTER SET utf8mb4",
                oldMaxLength: 350,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Asunto",
                table: "Documentos",
                type: "varchar(350) CHARACTER SET utf8mb4",
                maxLength: 350,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 1200,
                oldNullable: true);
        }
    }
}
