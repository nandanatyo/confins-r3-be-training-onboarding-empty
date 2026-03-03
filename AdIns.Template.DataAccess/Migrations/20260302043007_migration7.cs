using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr_ref_addr_id",
                table: "cust_addr");

            migrationBuilder.CreateIndex(
                name: "ix_cust_addr_cust_id",
                table: "cust_addr",
                column: "cust_id");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_customer",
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
                name: "fk_cust_addr_customer",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.DropIndex(
                name: "ix_cust_addr_cust_id",
                table: "cust_addr");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr",
                column: "ref_addr_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_ref_addr_ref_addr_id",
                table: "cust_addr",
                column: "ref_addr_id",
                principalTable: "ref_addr",
                principalColumn: "ref_addr_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
