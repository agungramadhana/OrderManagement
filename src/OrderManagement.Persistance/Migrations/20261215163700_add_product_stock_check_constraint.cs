using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OrderManagement.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class add_product_stock_check_constraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_M_Product_StockQuantity",
                table: "M_Product",
                sql: "[StockQuantity] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_M_Product_StockQuantity",
                table: "M_Product");
        }
    }
}
