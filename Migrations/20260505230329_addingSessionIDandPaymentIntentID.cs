using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BooksSpr2026_sec02.Migrations
{
    /// <inheritdoc />
    public partial class addingSessionIDandPaymentIntentID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentIntentID",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SessionID",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentIntentID",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "SessionID",
                table: "Orders");
        }
    }
}
