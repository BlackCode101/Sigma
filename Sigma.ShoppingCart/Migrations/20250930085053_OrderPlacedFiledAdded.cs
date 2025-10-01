using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sigma.ShoppingCart.Migrations
{
    /// <inheritdoc />
    public partial class OrderPlacedFiledAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OrderPlaced",
                table: "CartHeader",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderPlaced",
                table: "CartHeader");
        }
    }
}
