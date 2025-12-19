using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Precub_Alexandra_Oana_Lab4.Migrations
{
    /// <inheritdoc />
    public partial class updatepredcitionhistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PaymentType",
                table: "PredictionHistories",
                newName: "Payment_type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Payment_type",
                table: "PredictionHistories",
                newName: "PaymentType");
        }
    }
}
