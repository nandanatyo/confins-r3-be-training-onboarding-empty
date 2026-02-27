using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_cust_cust_id_1",
                table: "wishlist");

            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_product_product_id_1",
                table: "wishlist");

            migrationBuilder.DropIndex(
                name: "ix_wishlist_cust_id_1",
                table: "wishlist");

            migrationBuilder.DropIndex(
                name: "ix_wishlist_product_id_1",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "cust_id_1",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "product_id_1",
                table: "wishlist");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "cust_id_1",
                table: "wishlist",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "product_id_1",
                table: "wishlist",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_wishlist_cust_id_1",
                table: "wishlist",
                column: "cust_id_1");

            migrationBuilder.CreateIndex(
                name: "ix_wishlist_product_id_1",
                table: "wishlist",
                column: "product_id_1");

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_cust_cust_id_1",
                table: "wishlist",
                column: "cust_id_1",
                principalTable: "cust",
                principalColumn: "cust_id");

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_product_product_id_1",
                table: "wishlist",
                column: "product_id_1",
                principalTable: "product",
                principalColumn: "product_id");
        }
    }
}
