using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ref_identity_type_id",
                table: "cust",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust",
                column: "ref_identity_type_id");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_ref_identity_types",
                table: "cust",
                column: "ref_identity_type_id",
                principalTable: "ref_identity_type",
                principalColumn: "ref_identity_type_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cust_ref_identity_types",
                table: "cust");

            migrationBuilder.DropIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "ref_identity_type_id",
                table: "cust");
        }
    }
}
