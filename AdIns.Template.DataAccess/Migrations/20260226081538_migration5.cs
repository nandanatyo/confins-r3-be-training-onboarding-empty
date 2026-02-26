using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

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
                name: "fk_cust_ref_identity_type_ref_identity_type",
                table: "cust");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_cust_cust_id",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.DropIndex(
                name: "ix_cust_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.CreateTable(
                name: "ref_bank",
                columns: table => new
                {
                    ref_bank_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    bank_branch = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_bank", x => x.ref_bank_id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cust_addr_ref_addr_id",
                table: "cust_addr",
                column: "ref_addr_id");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_ref_identity_type",
                table: "cust",
                column: "ref_identity_type",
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
                name: "fk_cust_ref_identity_type",
                table: "cust");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_cust",
                table: "cust_addr");

            migrationBuilder.DropForeignKey(
                name: "fk_cust_addr_ref_addr",
                table: "cust_addr");

            migrationBuilder.DropTable(
                name: "ref_bank");

            migrationBuilder.DropIndex(
                name: "ix_cust_addr_ref_addr_id",
                table: "cust_addr");

            migrationBuilder.CreateIndex(
                name: "ix_cust_addr_ref_addr",
                table: "cust_addr",
                column: "ref_addr");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_ref_identity_type_ref_identity_type",
                table: "cust",
                column: "ref_identity_type",
                principalTable: "ref_identity_type",
                principalColumn: "ref_identity_type_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_cust_cust_id",
                table: "cust_addr",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_cust_addr_ref_addr_ref_addr",
                table: "cust_addr",
                column: "ref_addr",
                principalTable: "ref_addr",
                principalColumn: "ref_addr_id");
        }
    }
}
