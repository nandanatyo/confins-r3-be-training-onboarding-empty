using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class initialMigration7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_d_order_h_order_h_id",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_shipping_order_h_order_h_id",
                table: "shipping");

            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_cust_cust_id",
                table: "wishlist");

            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_product_product_id",
                table: "wishlist");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_order_h",
                table: "order_d",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_order_h_shipping",
                table: "shipping",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_cust",
                table: "wishlist",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_product",
                table: "wishlist",
                column: "product_id",
                principalTable: "product",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_d_order_h",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_order_h_shipping",
                table: "shipping");

            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_cust",
                table: "wishlist");

            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_product",
                table: "wishlist");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_order_h_order_h_id",
                table: "order_d",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_shipping_order_h_order_h_id",
                table: "shipping",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_cust_cust_id",
                table: "wishlist",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_product_product_id",
                table: "wishlist",
                column: "product_id",
                principalTable: "product",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
