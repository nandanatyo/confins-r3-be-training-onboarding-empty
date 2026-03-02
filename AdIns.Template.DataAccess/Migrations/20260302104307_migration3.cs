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
                name: "master_seq_no",
                table: "master_sequence");

            migrationBuilder.AddColumn<string>(
                name: "notes",
                table: "order_h",
                type: "character varying(4000)",
                maxLength: 4000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "order_stat",
                table: "order_h",
                type: "character varying(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "sequence_name",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<string>(
                name: "master_seq_code",
                table: "master_sequence",
                type: "character varying(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "notes",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "order_stat",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "master_seq_code",
                table: "master_sequence");

            migrationBuilder.AlterColumn<string>(
                name: "sequence_name",
                table: "master_sequence",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<int>(
                name: "master_seq_no",
                table: "master_sequence",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
