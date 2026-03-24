using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_emp_tax_scheme_employee_id",
                table: "emp_tax_scheme",
                column: "employee_id");

            migrationBuilder.AddForeignKey(
                name: "FK_EMP_TAX_SCHEME_EMPLOYEE",
                table: "emp_tax_scheme",
                column: "employee_id",
                principalTable: "employee",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EMP_TAX_SCHEME_EMPLOYEE",
                table: "emp_tax_scheme");

            migrationBuilder.DropIndex(
                name: "ix_emp_tax_scheme_employee_id",
                table: "emp_tax_scheme");
        }
    }
}
