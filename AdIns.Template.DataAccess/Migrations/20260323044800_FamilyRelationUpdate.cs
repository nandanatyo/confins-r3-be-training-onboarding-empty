using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FamilyRelationUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_employee_family_ref_family_relation_id",
                table: "employee_family");

            migrationBuilder.CreateIndex(
                name: "ix_employee_family_ref_family_relation_id",
                table: "employee_family",
                column: "ref_family_relation_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_employee_family_ref_family_relation_id",
                table: "employee_family");

            migrationBuilder.CreateIndex(
                name: "ix_employee_family_ref_family_relation_id",
                table: "employee_family",
                column: "ref_family_relation_id",
                unique: true);
        }
    }
}
