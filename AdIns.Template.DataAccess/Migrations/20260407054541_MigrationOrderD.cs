using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MigrationOrderD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "order_d",
                columns: table => new
                {
                    order_d_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    order_h_id = table.Column<long>(type: "bigint", nullable: false),
                    product_id = table.Column<long>(type: "bigint", nullable: false),
                    qty = table.Column<int>(type: "integer", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_d", x => x.order_d_id);
                    table.ForeignKey(
                        name: "order_d_order_h",
                        column: x => x.order_h_id,
                        principalTable: "order_h",
                        principalColumn: "order_h_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "order_d_product",
                        column: x => x.product_id,
                        principalTable: "product",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_order_d_order_h_id",
                table: "order_d",
                column: "order_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_d_product_id",
                table: "order_d",
                column: "product_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_d");
        }
    }
}
