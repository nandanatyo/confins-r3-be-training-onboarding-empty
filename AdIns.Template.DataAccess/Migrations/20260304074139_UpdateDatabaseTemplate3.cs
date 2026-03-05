using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_d_order_h_order_hs_order_h_id",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_order_d_product_products_product_id",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_product_category",
                table: "product");

            migrationBuilder.DropIndex(
                name: "ix_order_d_order_hs_order_h_id",
                table: "order_d");

            migrationBuilder.DropIndex(
                name: "ix_order_d_products_product_id",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "wishlist");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "shipping");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_identity_type");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "ref_addr");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "product");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "order_h");

            migrationBuilder.DropColumn(
                name: "order_hs_order_h_id",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "products_product_id",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "master_sequence");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "cust_addr");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "cust");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "category");

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "wishlist",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "wishlist",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "wishlist",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "shipping",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "shipping",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "shipping",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "ref_identity_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "ref_identity_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "ref_identity_type",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "ref_addr",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "ref_addr",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "ref_addr",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "product",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "product",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "product",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "order_h",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "order_h",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "order_h",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "order_d",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "order_d",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "order_d",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "master_sequence",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "master_sequence",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "master_seq_no",
                table: "master_sequence",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "master_sequence",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sequence_code",
                table: "master_sequence",
                type: "character varying(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "cust_addr",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "cust_addr",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "cust_addr",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "cust",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "cust",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "cust",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "category",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "category",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "category",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_order_d_order_h_id",
                table: "order_d",
                column: "order_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_d_product_id",
                table: "order_d",
                column: "product_id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_order_h_order_h_id",
                table: "order_d",
                column: "order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_product_product_id",
                table: "order_d",
                column: "product_id",
                principalTable: "product",
                principalColumn: "product_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_product_category_category_id",
                table: "product",
                column: "category_id",
                principalTable: "category",
                principalColumn: "category_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_order_d_order_h_order_h_id",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_order_d_product_product_id",
                table: "order_d");

            migrationBuilder.DropForeignKey(
                name: "fk_product_category_category_id",
                table: "product");

            migrationBuilder.DropIndex(
                name: "ix_order_d_order_h_id",
                table: "order_d");

            migrationBuilder.DropIndex(
                name: "ix_order_d_product_id",
                table: "order_d");

            migrationBuilder.DropColumn(
                name: "sequence_code",
                table: "master_sequence");

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "wishlist",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "wishlist",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "wishlist",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "wishlist",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "shipping",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "shipping",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "shipping",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "shipping",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "ref_identity_type",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "ref_identity_type",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "ref_identity_type",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_identity_type",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "ref_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "ref_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "ref_addr",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "ref_addr",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "product",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "product",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "product",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "product",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "order_h",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "order_h",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "order_h",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "order_h",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "order_d",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "order_d",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "order_d",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<long>(
                name: "order_hs_order_h_id",
                table: "order_d",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "products_product_id",
                table: "order_d",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "order_d",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "master_sequence",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "master_seq_no",
                table: "master_sequence",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "master_sequence",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "master_sequence",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "cust_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "cust_addr",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "cust_addr",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "cust_addr",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "cust",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "cust",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "cust",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "cust",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_upd",
                table: "category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "usr_crt",
                table: "category",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "integrity_value",
                table: "category",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "category",
                type: "xid",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_order_d_order_hs_order_h_id",
                table: "order_d",
                column: "order_hs_order_h_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_d_products_product_id",
                table: "order_d",
                column: "products_product_id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_order_h_order_hs_order_h_id",
                table: "order_d",
                column: "order_hs_order_h_id",
                principalTable: "order_h",
                principalColumn: "order_h_id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_d_product_products_product_id",
                table: "order_d",
                column: "products_product_id",
                principalTable: "product",
                principalColumn: "product_id");

            migrationBuilder.AddForeignKey(
                name: "fk_product_category",
                table: "product",
                column: "category_id",
                principalTable: "category",
                principalColumn: "category_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
