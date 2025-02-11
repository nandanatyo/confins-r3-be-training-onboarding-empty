using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDataBaseTemplate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "ref_identity_type",
                columns: table => new
                {
                    ref_identity_type_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    identity_type_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    identity_type_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    cust_id = table.Column<long>(type: "bigint", maxLength: 20, nullable: false),
                    ref_addr_id = table.Column<long>(type: "bigint", maxLength: 100, nullable: false),
                    address = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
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
                name: "ix_cust_addr_cust_id",
                table: "cust_addr",
                column: "cust_id");

            migrationBuilder.CreateIndex(
                name: "ix_cust_addr_ref_addr_id",
                table: "cust_addr",
                column: "ref_addr_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cust_addr");

            migrationBuilder.DropTable(
                name: "ref_identity_type");

            migrationBuilder.DropTable(
                name: "ref_addr");
        }
    }
}
