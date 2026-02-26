using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_shipping_order_h",
                table: "order_d");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_order_h",
                table: "order_d",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_d_order_h",
                table: "order_d");

            migrationBuilder.AddForeignKey(
                name: "fk_shipping_order_h",
                table: "order_d",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
