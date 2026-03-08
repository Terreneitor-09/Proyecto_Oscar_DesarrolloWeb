using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyecto_Oscar.Migrations
{
    /// <inheritdoc />
    public partial class ApartadoCompletado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Completado",
                table: "Tareas",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Completado",
                table: "Tareas");
        }
    }
}
