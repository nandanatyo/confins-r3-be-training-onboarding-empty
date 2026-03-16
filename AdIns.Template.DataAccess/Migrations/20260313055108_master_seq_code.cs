using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class master_seq_code : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "sequence_no",
                table: "master_sequence");

            migrationBuilder.AddColumn<long>(
                name: "seq_no",
                table: "master_sequence",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "seq_no",
                table: "master_sequence");

            migrationBuilder.AddColumn<int>(
                name: "sequence_no",
                table: "master_sequence",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
