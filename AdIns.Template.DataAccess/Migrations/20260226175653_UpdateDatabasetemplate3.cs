using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabasetemplate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "master_sequence",
                columns: table => new
                {
                    master_sequence_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sequence_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seq_no = table.Column<int>(type: "integer", nullable: false),
                    master_seq_no = table.Column<int>(type: "integer", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_master_sequence", x => x.master_sequence_id);
                });

            migrationBuilder.CreateTable(
                name: "order_h",
                columns: table => new
                {
                    order_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cust_id = table.Column<long>(type: "bigint", nullable: false),
                    order_no = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    order_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    customers_cust_id = table.Column<long>(type: "bigint", nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_h", x => x.order_h_id);
                    table.ForeignKey(
                        name: "fk_order_h_cust_customers_cust_id",
                        column: x => x.customers_cust_id,
                        principalTable: "cust",
                        principalColumn: "cust_id");
                });

            migrationBuilder.CreateTable(
                name: "wishlist",
                columns: table => new
                {
                    wishlist_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cust_id = table.Column<long>(type: "bigint", nullable: false),
                    product_id = table.Column<long>(type: "bigint", nullable: false),
                    customers_cust_id = table.Column<long>(type: "bigint", nullable: true),
                    products_product_id = table.Column<long>(type: "bigint", nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_wishlist", x => x.wishlist_id);
                    table.ForeignKey(
                        name: "fk_wishlist_cust_customers_cust_id",
                        column: x => x.customers_cust_id,
                        principalTable: "cust",
                        principalColumn: "cust_id");
                    table.ForeignKey(
                        name: "fk_wishlist_product_products_product_id",
                        column: x => x.products_product_id,
                        principalTable: "product",
                        principalColumn: "product_id");
                });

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
                    order_hs_order_h_id = table.Column<long>(type: "bigint", nullable: true),
                    products_product_id = table.Column<long>(type: "bigint", nullable: true),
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
                        name: "fk_order_d_order_h_order_hs_order_h_id",
                        column: x => x.order_hs_order_h_id,
                        principalTable: "order_h",
                        principalColumn: "order_h_id");
                    table.ForeignKey(
                        name: "fk_order_d_product_products_product_id",
                        column: x => x.products_product_id,
                        principalTable: "product",
                        principalColumn: "product_id");
                });

            migrationBuilder.CreateTable(
                name: "shipping",
                columns: table => new
                {
                    shipping_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    order_h_id = table.Column<long>(type: "bigint", nullable: false),
                    shipping_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    reciver_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    shipping_stat = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    order_hs_order_h_id = table.Column<long>(type: "bigint", nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shipping", x => x.shipping_id);
                    table.ForeignKey(
                        name: "fk_shipping_order_h_order_hs_order_h_id",
                        column: x => x.order_hs_order_h_id,
                        principalTable: "order_h",
                        principalColumn: "order_h_id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_order_d_order_hs_order_h_id",
                table: "order_d",
                column: "order_hs_order_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_d_products_product_id",
                table: "order_d",
                column: "products_product_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_h_customers_cust_id",
                table: "order_h",
                column: "customers_cust_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipping_order_hs_order_h_id",
                table: "shipping",
                column: "order_hs_order_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_wishlist_customers_cust_id",
                table: "wishlist",
                column: "customers_cust_id");

            migrationBuilder.CreateIndex(
                name: "ix_wishlist_products_product_id",
                table: "wishlist",
                column: "products_product_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "master_sequence");

            migrationBuilder.DropTable(
                name: "order_d");

            migrationBuilder.DropTable(
                name: "shipping");

            migrationBuilder.DropTable(
                name: "wishlist");

            migrationBuilder.DropTable(
                name: "order_h");
        }
    }
}
