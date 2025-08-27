using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseRegistrationApi.Migrations
{
    /// <inheritdoc />
    public partial class uniqueIndexToevoegen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateIndex(
                name: "IX_Inschrijvingen_StudentId_CursusId",
                table: "Inschrijvingen",
                columns: new[] { "StudentId", "CursusId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateIndex(
                name: "IX_Inschrijvingen_StudentId",
                table: "Inschrijvingen",
                column: "StudentId");
        }
    }
}
