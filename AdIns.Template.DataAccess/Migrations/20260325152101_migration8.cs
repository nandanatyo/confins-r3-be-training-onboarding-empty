using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ref_zip_code_id",
                table: "office",
                newName: "ref_zipcode_id");

            migrationBuilder.RenameIndex(
                name: "ix_office_ref_zip_code_id",
                table: "office",
                newName: "ix_office_ref_zipcode_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ref_zipcode_id",
                table: "office",
                newName: "ref_zip_code_id");

            migrationBuilder.RenameIndex(
                name: "ix_office_ref_zipcode_id",
                table: "office",
                newName: "ix_office_ref_zip_code_id");
        }
    }
}
