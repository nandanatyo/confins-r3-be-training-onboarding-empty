using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_wish_list_cust_cust_id",
                table: "wish_list");

            migrationBuilder.DropForeignKey(
                name: "fk_wish_list_product_product_id",
                table: "wish_list");

            migrationBuilder.DropPrimaryKey(
                name: "pk_wish_list",
                table: "wish_list");

            migrationBuilder.RenameTable(
                name: "wish_list",
                newName: "wishlist");

            migrationBuilder.RenameIndex(
                name: "ix_wish_list_product_id",
                table: "wishlist",
                newName: "ix_wishlist_product_id");

            migrationBuilder.RenameIndex(
                name: "ix_wish_list_cust_id",
                table: "wishlist",
                newName: "ix_wishlist_cust_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_wishlist",
                table: "wishlist",
                column: "wishlist_id");

            migrationBuilder.CreateTable(
                name: "master_sequence",
                columns: table => new
                {
                    master_sequence_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sequence_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seq_no = table.Column<long>(type: "bigint", nullable: false),
                    master_seq_no = table.Column<long>(type: "bigint", nullable: false),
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
                    sub_total = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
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
                        name: "fk_order_d_order_h",
                        column: x => x.order_h_id,
                        principalTable: "order_h",
                        principalColumn: "order_h_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "shipping",
                columns: table => new
                {
                    shipping_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    order_h_id = table.Column<long>(type: "bigint", nullable: false),
                    shipping_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    reciver_name = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    shipping_stat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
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
                        name: "fk_shipping_order_h",
                        column: x => x.order_h_id,
                        principalTable: "order_h",
                        principalColumn: "order_h_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_order_d_order_h_id",
                table: "order_d",
                column: "order_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_shipping_order_h_id",
                table: "shipping",
                column: "order_h_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_cust",
                table: "wishlist",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_wishlist_product",
                table: "wishlist",
                column: "product_id",
                principalTable: "product",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_cust",
                table: "wishlist");

            migrationBuilder.DropForeignKey(
                name: "fk_wishlist_product",
                table: "wishlist");

            migrationBuilder.DropTable(
                name: "master_sequence");

            migrationBuilder.DropTable(
                name: "order_d");

            migrationBuilder.DropTable(
                name: "shipping");

            migrationBuilder.DropTable(
                name: "order_h");

            migrationBuilder.DropPrimaryKey(
                name: "pk_wishlist",
                table: "wishlist");

            migrationBuilder.RenameTable(
                name: "wishlist",
                newName: "wish_list");

            migrationBuilder.RenameIndex(
                name: "ix_wishlist_product_id",
                table: "wish_list",
                newName: "ix_wish_list_product_id");

            migrationBuilder.RenameIndex(
                name: "ix_wishlist_cust_id",
                table: "wish_list",
                newName: "ix_wish_list_cust_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_wish_list",
                table: "wish_list",
                column: "wishlist_id");

            migrationBuilder.AddForeignKey(
                name: "fk_wish_list_cust_cust_id",
                table: "wish_list",
                column: "cust_id",
                principalTable: "cust",
                principalColumn: "cust_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_wish_list_product_product_id",
                table: "wish_list",
                column: "product_id",
                principalTable: "product",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
