using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHR.Migrations
{
    /// <summary>
    /// Links each CV analysis (AnalyseCV) to the application (Candidature) it belongs to.
    /// The column is nullable so existing analyses are kept.
    /// </summary>
    public partial class AddCandidatureToAnalyseCV : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCandidature",
                table: "AnalyseCV",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnalyseCV_IdCandidature",
                table: "AnalyseCV",
                column: "IdCandidature");

            migrationBuilder.AddForeignKey(
                name: "FK_AnalyseCV_Candidature_IdCandidature",
                table: "AnalyseCV",
                column: "IdCandidature",
                principalTable: "Candidature",
                principalColumn: "IdCandidature",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnalyseCV_Candidature_IdCandidature",
                table: "AnalyseCV");

            migrationBuilder.DropIndex(
                name: "IX_AnalyseCV_IdCandidature",
                table: "AnalyseCV");

            migrationBuilder.DropColumn(
                name: "IdCandidature",
                table: "AnalyseCV");
        }
    }
}
