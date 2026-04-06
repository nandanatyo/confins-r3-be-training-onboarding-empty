using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "office_bank_id",
                table: "office_bank_acc",
                newName: "office_bank_acc_id");

            migrationBuilder.Sql(@"
    ALTER TABLE master_sequence
    ALTER COLUMN is_year TYPE smallint
    USING is_year::smallint;
");

            migrationBuilder.Sql(@"
    ALTER TABLE master_sequence
    ALTER COLUMN is_month TYPE smallint
    USING is_month::smallint;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "office_bank_acc_id",
                table: "office_bank_acc",
                newName: "office_bank_id");

            migrationBuilder.AlterColumn<char>(
                name: "is_year",
                table: "master_sequence",
                type: "character(1)",
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");

            migrationBuilder.AlterColumn<char>(
                name: "is_month",
                table: "master_sequence",
                type: "character(1)",
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "smallint");
        }
    }
}
