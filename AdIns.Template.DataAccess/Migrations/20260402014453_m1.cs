using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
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
                    master_sequence_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    seq_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    seq_no = table.Column<int>(type: "integer", nullable: false),
                    length_no = table.Column<int>(type: "integer", nullable: false),
                    prefix = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    is_month = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    is_year = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    suffix = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    delimited = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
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
                name: "ref_bank",
                columns: table => new
                {
                    ref_bank_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                name: "ref_curr",
                columns: table => new
                {
                    ref_curr_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    curr_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    curr_code = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    is_active = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_curr", x => x.ref_curr_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_master",
                columns: table => new
                {
                    ref_master_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    master_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    desc = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_master", x => x.ref_master_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_office",
                columns: table => new
                {
                    ref_office_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    office_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    office_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    addr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    rt = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    rw = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    zipcode = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    phn_area = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    phn = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_active = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_office", x => x.ref_office_id);
                });

            migrationBuilder.CreateTable(
                name: "ref_payment_alloc",
                columns: table => new
                {
                    ref_payment_alloc_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    payment_alloc_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    payment_allocation_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_active = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    base_coa = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    is_payment_receive = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    is_petty_cash = table.Column<char>(type: "character(1)", maxLength: 1, nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ref_payment_alloc", x => x.ref_payment_alloc_id);
                });

            migrationBuilder.CreateTable(
                name: "office_bank_acc",
                columns: table => new
                {
                    office_bank_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ref_office_id = table.Column<long>(type: "bigint", nullable: false),
                    office_bank_acc_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    office_bank_acc_branch = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    office_bank_acc_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    office_bank_acc_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ref_bank_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_curr_id = table.Column<long>(type: "bigint", nullable: false),
                    mr_bank_acc_purpose = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    end_bal_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    bank_acc_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fk_officebankacc_refoffice = table.Column<long>(type: "bigint", nullable: false),
                    fk_officebankacc_refbank = table.Column<long>(type: "bigint", nullable: false),
                    fk_officebankacc_refcurr = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_office_bank_acc", x => x.office_bank_id);
                    table.ForeignKey(
                        name: "fk_office_bank_acc_ref_bank_fk_officebankacc_refbank",
                        column: x => x.fk_officebankacc_refbank,
                        principalTable: "ref_bank",
                        principalColumn: "ref_bank_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_office_bank_acc_ref_curr_fk_officebankacc_refcurr",
                        column: x => x.fk_officebankacc_refcurr,
                        principalTable: "ref_curr",
                        principalColumn: "ref_curr_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_office_bank_acc_ref_office_fk_officebankacc_refoffice",
                        column: x => x.fk_officebankacc_refoffice,
                        principalTable: "ref_office",
                        principalColumn: "ref_office_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "oth_trx_h",
                columns: table => new
                {
                    oth_trx_h_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    oth_trx_h_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    post_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    value_dt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    oth_trx_type_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    office_bank_acc_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ref_curr_id = table.Column<long>(type: "bigint", nullable: false),
                    oth_trx_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    ref_wop_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    notes = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    journal_no = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    fk_othtrxh_officebankacc = table.Column<long>(type: "bigint", nullable: false),
                    fk_othtrxh_refcurr = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_oth_trx_h", x => x.oth_trx_h_id);
                    table.ForeignKey(
                        name: "fk_oth_trx_h_office_bank_acc_fk_othtrxh_officebankacc",
                        column: x => x.fk_othtrxh_officebankacc,
                        principalTable: "office_bank_acc",
                        principalColumn: "office_bank_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_oth_trx_h_ref_curr_fk_othtrxh_refcurr",
                        column: x => x.fk_othtrxh_refcurr,
                        principalTable: "ref_curr",
                        principalColumn: "ref_curr_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "oth_trx_d",
                columns: table => new
                {
                    oth_trx_d_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    oth_trx_h_id = table.Column<long>(type: "bigint", nullable: false),
                    ref_payment_alloc_id = table.Column<long>(type: "bigint", nullable: false),
                    trx_descr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    trx_amt = table.Column<decimal>(type: "numeric(17,2)", nullable: false),
                    ref_office_id = table.Column<long>(type: "bigint", nullable: false),
                    fk_othtrxd_othtrxh = table.Column<long>(type: "bigint", nullable: false),
                    fk_othtrxd_refpaymentalloc = table.Column<long>(type: "bigint", nullable: false),
                    fk_othtrxd_refoffice = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_oth_trx_d", x => x.oth_trx_d_id);
                    table.ForeignKey(
                        name: "fk_oth_trx_d_oth_trx_h_fk_othtrxd_othtrxh",
                        column: x => x.fk_othtrxd_othtrxh,
                        principalTable: "oth_trx_h",
                        principalColumn: "oth_trx_h_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_oth_trx_d_ref_office_fk_othtrxd_refoffice",
                        column: x => x.fk_othtrxd_refoffice,
                        principalTable: "ref_office",
                        principalColumn: "ref_office_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_oth_trx_d_ref_payment_alloc_fk_othtrxd_refpaymentalloc",
                        column: x => x.fk_othtrxd_refpaymentalloc,
                        principalTable: "ref_payment_alloc",
                        principalColumn: "ref_payment_alloc_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_office_bank_acc_fk_officebankacc_refbank",
                table: "office_bank_acc",
                column: "fk_officebankacc_refbank");

            migrationBuilder.CreateIndex(
                name: "ix_office_bank_acc_fk_officebankacc_refcurr",
                table: "office_bank_acc",
                column: "fk_officebankacc_refcurr");

            migrationBuilder.CreateIndex(
                name: "ix_office_bank_acc_fk_officebankacc_refoffice",
                table: "office_bank_acc",
                column: "fk_officebankacc_refoffice");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_d_fk_othtrxd_othtrxh",
                table: "oth_trx_d",
                column: "fk_othtrxd_othtrxh");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_d_fk_othtrxd_refoffice",
                table: "oth_trx_d",
                column: "fk_othtrxd_refoffice");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_d_fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d",
                column: "fk_othtrxd_refpaymentalloc");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_h_fk_othtrxh_officebankacc",
                table: "oth_trx_h",
                column: "fk_othtrxh_officebankacc");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_h_fk_othtrxh_refcurr",
                table: "oth_trx_h",
                column: "fk_othtrxh_refcurr");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "master_sequence");

            migrationBuilder.DropTable(
                name: "oth_trx_d");

            migrationBuilder.DropTable(
                name: "ref_master");

            migrationBuilder.DropTable(
                name: "oth_trx_h");

            migrationBuilder.DropTable(
                name: "ref_payment_alloc");

            migrationBuilder.DropTable(
                name: "office_bank_acc");

            migrationBuilder.DropTable(
                name: "ref_bank");

            migrationBuilder.DropTable(
                name: "ref_curr");

            migrationBuilder.DropTable(
                name: "ref_office");
        }
    }
}
