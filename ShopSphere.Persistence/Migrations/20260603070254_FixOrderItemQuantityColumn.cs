using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopSphere.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixOrderItemQuantityColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quatntity",
                table: "OrderItems",
                newName: "Quantity");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "OrderItems",
                newName: "Quatntity");
        }
    }
}
