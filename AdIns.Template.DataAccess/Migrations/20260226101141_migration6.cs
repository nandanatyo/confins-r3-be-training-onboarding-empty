using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "wishlist",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "wishlist",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "wishlist",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "wishlist",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "wishlist",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "wishlist",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "shipping",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "shipping",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "shipping",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "shipping",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "shipping",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "shipping",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "ref_identity_type",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "ref_identity_type",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "ref_identity_type",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "ref_identity_type",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "ref_identity_type",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_identity_type",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "ref_bank",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "ref_bank",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "ref_bank",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "ref_bank",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "ref_bank",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_bank",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "ref_addr",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "ref_addr",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "ref_addr",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "ref_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "ref_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_addr",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "order_h",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "order_h",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "order_h",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "order_h",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "order_h",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "order_h",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "order_d",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "order_d",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "order_d",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "order_d",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "order_d",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "order_d",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "master_sequence",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "master_sequence",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "master_sequence",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "master_sequence",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "cust_addr",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "cust_addr",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "cust_addr",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "cust_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "cust_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "cust_addr",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_crt",
                table: "category",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "dtm_upd",
                table: "category",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "integrity_value",
                table: "category",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "usr_crt",
                table: "category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "usr_upd",
                table: "category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "category",
                type: "xid",
                rowVersion: true,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "ref_bank");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "ref_bank");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "ref_bank");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "ref_bank");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "ref_bank");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_bank");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "dtm_crt",
                table: "category");

            migrationBuilder.DropColumn(
                name: "dtm_upd",
                table: "category");

            migrationBuilder.DropColumn(
                name: "integrity_value",
                table: "category");

            migrationBuilder.DropColumn(
                name: "usr_crt",
                table: "category");

            migrationBuilder.DropColumn(
                name: "usr_upd",
                table: "category");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "category");
        }
    }
}
