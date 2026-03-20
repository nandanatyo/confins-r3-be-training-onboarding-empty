using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seq_no",
                table: "master_sequence");

            migrationBuilder.AlterColumn<int>(
                name: "master_seq_no",
                table: "master_sequence",
                type: "integer",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "master_seq_code",
                table: "master_sequence",
                type: "character varying(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "sequence_no",
                table: "master_sequence",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "master_seq_code",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "sequence_no",
                table: "master_sequence");

            migrationBuilder.AlterColumn<long>(
                name: "master_seq_no",
                table: "master_sequence",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<long>(
                name: "seq_no",
                table: "master_sequence",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
