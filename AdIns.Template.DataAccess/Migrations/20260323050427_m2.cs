using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_employeefamily_employee",
                table: "employee_family");

            migrationBuilder.AlterColumn<long>(
                name: "employee_family_id",
                table: "employee_family",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateIndex(
                name: "ix_employee_family_employee_id",
                table: "employee_family",
                column: "employee_id");

            migrationBuilder.AddForeignKey(
                name: "fk_employeefamily_employee",
                table: "employee_family",
                column: "employee_id",
                principalTable: "employee",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_employeefamily_employee",
                table: "employee_family");

            migrationBuilder.DropIndex(
                name: "ix_employee_family_employee_id",
                table: "employee_family");

            migrationBuilder.AlterColumn<long>(
                name: "employee_family_id",
                table: "employee_family",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddForeignKey(
                name: "fk_employeefamily_employee",
                table: "employee_family",
                column: "employee_family_id",
                principalTable: "employee",
                principalColumn: "employee_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
