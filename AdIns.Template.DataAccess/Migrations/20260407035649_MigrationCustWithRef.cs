using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MigrationCustWithRef : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "bank_name",
                table: "ref_bank",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateTable(
                name: "cust",
                columns: table => new
                {
                    cust_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cust_full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    dob = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ref_identity_type_id = table.Column<long>(type: "bigint", nullable: false),
                    bank_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bank_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    bank_account_no = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    id_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    gender = table.Column<string>(type: "char(1)", maxLength: 1, nullable: false),
                    is_married = table.Column<bool>(type: "boolean", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cust", x => x.cust_id);
                    table.ForeignKey(
                        name: "fk_cust_ref_identity_type",
                        column: x => x.ref_identity_type_id,
                        principalTable: "ref_identity_type",
                        principalColumn: "ref_identity_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust",
                column: "ref_identity_type_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cust");

            migrationBuilder.AlterColumn<string>(
                name: "bank_name",
                table: "ref_bank",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);
        }
    }
}
