using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cust_ref_identity_type_ref_id_types_ref_identity_type_id",
                table: "cust");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_cust_cust_id",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr_ref_addr_id",
                table: "cust_addr");

            migrationBuilder.DropIndex(
                name: "ix_cust_ref_id_types_ref_identity_type_id",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "ref_id_types_ref_identity_type_id",
                table: "cust");

            migrationBuilder.AddColumn<string>(
                name: "bank_account_no",
                table: "cust",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "bank_branch",
                table: "cust",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "bank_name",
                table: "cust",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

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
                name: "fk_cust_refidentity",
                table: "cust",
                column: "ref_identity_type_id",
                principalTable: "ref_identity_type",
                principalColumn: "ref_identity_type_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_cust",
                table: "cust_addr",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr",
                column: "ref_addr_id",
                principalTable: "ref_addr",
                principalColumn: "ref_addr_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_cust_refidentity",
                table: "cust");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_cust",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.DropIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "bank_account_no",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "bank_branch",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "bank_name",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "ref_identity_type_id",
                table: "cust");

            migrationBuilder.AddColumn<long>(
                name: "ref_id_types_ref_identity_type_id",
                table: "cust",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_cust_ref_id_types_ref_identity_type_id",
                table: "cust",
                column: "ref_id_types_ref_identity_type_id");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_ref_identity_type_ref_id_types_ref_identity_type_id",
                table: "cust",
                column: "ref_id_types_ref_identity_type_id",
                principalTable: "ref_identity_type",
                principalColumn: "ref_identity_type_id");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_cust_cust_id",
                table: "cust_addr",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_ref_addr_ref_addr_id",
                table: "cust_addr",
                column: "ref_addr_id",
                principalTable: "ref_addr",
                principalColumn: "ref_addr_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
