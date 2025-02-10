using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE shipping ALTER COLUMN shipping_dt SET DATA TYPE timestamp without time zone USING to_timestamp(shipping_dt);");
            migrationBuilder.AlterColumn<DateTime>(
                name: "shipping_dt",
                table: "shipping",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "shipping_dt",
                table: "shipping",
                type: "integer",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");
        }
    }
}
