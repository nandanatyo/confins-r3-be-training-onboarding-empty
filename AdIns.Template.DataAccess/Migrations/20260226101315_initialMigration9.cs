using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class initialMigration9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "subtotal",
                table: "order_d",
                type: "numeric(17,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(17,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "subtotal",
                table: "order_d",
                type: "decimal(17,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(17,2)");
        }
    }
}
