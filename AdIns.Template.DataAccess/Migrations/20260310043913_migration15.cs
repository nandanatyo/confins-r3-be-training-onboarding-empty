using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "reff_addr_id",
                table: "cust_addr",
                newName: "ref_addr_id");

            migrationBuilder.RenameIndex(
                name: "ix_cust_addr_reff_addr_id",
                table: "cust_addr",
                newName: "ix_cust_addr_ref_addr_id");

            migrationBuilder.RenameColumn(
                name: "reff_identity_type_id",
                table: "cust",
                newName: "ref_identity_type_id");

            migrationBuilder.RenameIndex(
                name: "ix_cust_reff_identity_type_id",
                table: "cust",
                newName: "ix_cust_ref_identity_type_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ref_addr_id",
                table: "cust_addr",
                newName: "reff_addr_id");

            migrationBuilder.RenameIndex(
                name: "ix_cust_addr_ref_addr_id",
                table: "cust_addr",
                newName: "ix_cust_addr_reff_addr_id");

            migrationBuilder.RenameColumn(
                name: "ref_identity_type_id",
                table: "cust",
                newName: "reff_identity_type_id");

            migrationBuilder.RenameIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust",
                newName: "ix_cust_reff_identity_type_id");
        }
    }
}
