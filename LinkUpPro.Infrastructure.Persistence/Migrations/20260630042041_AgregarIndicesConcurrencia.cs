using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LinkUpPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarIndicesConcurrencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ataques_PartidaId",
                table: "Ataques");

            migrationBuilder.CreateIndex(
                name: "IX_Ataques_PartidaId_AtacanteId_Fila_Columna",
                table: "Ataques",
                columns: new[] { "PartidaId", "AtacanteId", "Fila", "Columna" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ataques_PartidaId_AtacanteId_Fila_Columna",
                table: "Ataques");

            migrationBuilder.CreateIndex(
                name: "IX_Ataques_PartidaId",
                table: "Ataques",
                column: "PartidaId");
        }
    }
}
