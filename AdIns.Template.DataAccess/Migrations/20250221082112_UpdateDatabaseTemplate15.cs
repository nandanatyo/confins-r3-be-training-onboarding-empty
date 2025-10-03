using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_shipping_order_h_id",
                table: "shipping");

            migrationBuilder.AlterColumn<string>(
                name: "receiver_name",
                table: "shipping",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "fk_shipping_order_h",
                table: "shipping",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_shipping_order_h",
                table: "shipping");

            migrationBuilder.AlterColumn<int>(
                name: "receiver_name",
                table: "shipping",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddForeignKey(
                name: "fk_shipping_order_h_id",
                table: "shipping",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
