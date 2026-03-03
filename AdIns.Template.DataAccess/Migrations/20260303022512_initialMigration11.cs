using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class initialMigration11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_h_shipping",
                table: "shipping");

            migrationBuilder.DropTable(
                name: "order_d");

            migrationBuilder.DropTable(
                name: "order_h");

            migrationBuilder.DropIndex(
                name: "ix_shipping_order_h_id",
                table: "shipping");

            migrationBuilder.AddColumn<string>(
                name: "master_s_eq_code",
                table: "master_sequence",
                type: "character varying(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "master_s_eq_code",
                table: "master_sequence");

            migrationBuilder.CreateTable(
                name: "order_h",
                columns: table => new
                {
                    order_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cust_id = table.Column<long>(type: "bigint", nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    order_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    order_no = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_h", x => x.order_h_id);
                });

            migrationBuilder.CreateTable(
                name: "order_d",
                columns: table => new
                {
                    order_d_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    order_h_id = table.Column<long>(type: "bigint", nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    product_id = table.Column<long>(type: "bigint", nullable: false),
                    qty = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true),
                    subtotal = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_d", x => x.order_d_id);
                    table.ForeignKey(
                        name: "fk_order_d_order_h",
                        column: x => x.order_h_id,
                        principalTable: "order_h",
                        principalColumn: "order_h_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_shipping_order_h_id",
                table: "shipping",
                column: "order_h_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_order_d_order_h_id",
                table: "order_d",
                column: "order_h_id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_h_shipping",
                table: "shipping",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
