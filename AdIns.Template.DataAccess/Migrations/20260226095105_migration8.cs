using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_d_product",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_order_h_cust",
                table: "order_h");

            migrationBuilder.DropIndex(
                name: "ix_order_h_cust_id",
                table: "order_h");

            migrationBuilder.DropIndex(
                name: "ix_order_d_product_id",
                table: "order_d");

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

            migrationBuilder.AlterColumn<string>(
                name: "product_name",
                table: "product",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldMaxLength: 100);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<int>(
                name: "product_name",
                table: "product",
                type: "integer",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateIndex(
                name: "ix_order_h_cust_id",
                table: "order_h",
                column: "cust_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_d_product_id",
                table: "order_d",
                column: "product_id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_product",
                table: "order_d",
                column: "product_id",
                principalTable: "product",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_order_h_cust",
                table: "order_h",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
