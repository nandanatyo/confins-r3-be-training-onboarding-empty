using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ref_identity_type_id",
                table: "cust",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ref_identity_type",
                columns: table => new
                {
                    ref_identity_type_id = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust",
                column: "ref_identity_type_id");

            migrationBuilder.AddForeignKey(
                name: "fk_product_ref_identity_type",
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
                name: "fk_product_ref_identity_type",
                table: "cust");

            migrationBuilder.DropTable(
                name: "ref_identity_type");

            migrationBuilder.DropIndex(
                name: "ix_cust_ref_identity_type_id",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "ref_identity_type_id",
                table: "cust");
        }
    }
}
