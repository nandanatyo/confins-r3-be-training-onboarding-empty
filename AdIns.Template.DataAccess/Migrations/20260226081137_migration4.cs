using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "bank_account_id",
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

            migrationBuilder.CreateTable(
                name: "ref_addr",
                columns: table => new
                {
                    ref_addr_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ref_addr_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ref_addr_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_addr", x => x.ref_addr_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_bank",
                columns: table => new
                {
                    ref_bank_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    bank_branch = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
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

            migrationBuilder.CreateTable(
                name: "ref_identity_type",
                columns: table => new
                {
                    ref_identity_type_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    identity_type_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    identity_type_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_identity_type", x => x.ref_identity_type_id);
                });

            migrationBuilder.CreateTable(
                name: "cust_addr",
                columns: table => new
                {
                    cust_addr_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ref_addr_id = table.Column<long>(type: "bigint", nullable: false),
                    cust_id = table.Column<long>(type: "bigint", nullable: false),
                    address = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cust_addr", x => x.cust_addr_id);
                    table.ForeignKey(
                        name: "fk_cust_addr_cust",
                        column: x => x.cust_id,
                        principalTable: "cust",
                        principalColumn: "cust_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_cust_addr_ref_addr",
                        column: x => x.ref_addr_id,
                        principalTable: "ref_addr",
                        principalColumn: "ref_addr_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust",
                column: "ref_identity_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_cust_addr_cust_id",
                table: "cust_addr",
                column: "cust_id");

            migrationBuilder.CreateIndex(
                name: "ix_cust_addr_ref_addr_id",
                table: "cust_addr",
                column: "ref_addr_id");

            migrationBuilder.AddForeignKey(
                name: "fk_cust_ref_identity_type",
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
                name: "fk_cust_ref_identity_type",
                table: "cust");

            migrationBuilder.DropTable(
                name: "cust_addr");

            migrationBuilder.DropTable(
                name: "ref_bank");

            migrationBuilder.DropTable(
                name: "ref_identity_type");

            migrationBuilder.DropTable(
                name: "ref_addr");

            migrationBuilder.DropIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "bank_account_id",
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
        }
    }
}
