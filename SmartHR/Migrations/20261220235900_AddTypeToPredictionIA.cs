using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHR.Migrations
{
    /// <summary>
    /// Links each AI prediction (PredictionIA) to its type (TypePrediction).
    /// Nullable so existing predictions are kept.
    /// </summary>
    public partial class AddTypeToPredictionIA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdTypePrediction",
                table: "PredictionIA",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PredictionIA_IdTypePrediction",
                table: "PredictionIA",
                column: "IdTypePrediction");

            migrationBuilder.AddForeignKey(
                name: "FK_PredictionIA_TypePrediction_IdTypePrediction",
                table: "PredictionIA",
                column: "IdTypePrediction",
                principalTable: "TypePrediction",
                principalColumn: "IdTypePrediction",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PredictionIA_TypePrediction_IdTypePrediction",
                table: "PredictionIA");

            migrationBuilder.DropIndex(
                name: "IX_PredictionIA_IdTypePrediction",
                table: "PredictionIA");

            migrationBuilder.DropColumn(
                name: "IdTypePrediction",
                table: "PredictionIA");
        }
    }
}
