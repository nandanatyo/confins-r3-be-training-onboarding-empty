using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_product_ref_identity_type",
                table: "cust");

            migrationBuilder.DropForeignKey(
                name: "fk_customer_id",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_ref_addr_id",
                table: "cust_addr");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_ref_identity_type",
                table: "cust",
                column: "ref_identity_type_id",
                principalTable: "ref_identity_type",
                principalColumn: "ref_identity_type_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_cust",
                table: "cust_addr",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr",
                column: "ref_addr_id",
                principalTable: "ref_addr",
                principalColumn: "ref_addr_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cust_ref_identity_type",
                table: "cust");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_cust",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.AddForeignKey(
                name: "fk_product_ref_identity_type",
                table: "cust",
                column: "ref_identity_type_id",
                principalTable: "ref_identity_type",
                principalColumn: "ref_identity_type_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_customer_id",
                table: "cust_addr",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ref_addr_id",
                table: "cust_addr",
                column: "ref_addr_id",
                principalTable: "ref_addr",
                principalColumn: "ref_addr_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
