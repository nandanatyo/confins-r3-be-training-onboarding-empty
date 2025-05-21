using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate23 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_kk",
                table: "reseller");

            migrationBuilder.DropColumn(
                name: "is_ktp",
                table: "reseller");

            migrationBuilder.DropColumn(
                name: "is_sim",
                table: "reseller");

            migrationBuilder.AddColumn<long>(
                name: "ref_document_id",
                table: "reseller",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "ix_reseller_ref_document_id",
                table: "reseller",
                column: "ref_document_id");

            migrationBuilder.AddForeignKey(
                name: "fk_reseller_ref_document",
                table: "reseller",
                column: "ref_document_id",
                principalTable: "ref_document",
                principalColumn: "ref_document_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_reseller_ref_document",
                table: "reseller");

            migrationBuilder.DropIndex(
                name: "ix_reseller_ref_document_id",
                table: "reseller");

            migrationBuilder.DropColumn(
                name: "ref_document_id",
                table: "reseller");

            migrationBuilder.AddColumn<bool>(
                name: "is_kk",
                table: "reseller",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_ktp",
                table: "reseller",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_sim",
                table: "reseller",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
