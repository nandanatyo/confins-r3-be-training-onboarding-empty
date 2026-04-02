using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_office_bank_acc_ref_bank_fk_officebankacc_refbank",
                table: "office_bank_acc");

            migrationBuilder.DropForeignKey(
                name: "fk_office_bank_acc_ref_curr_fk_officebankacc_refcurr",
                table: "office_bank_acc");

            migrationBuilder.DropForeignKey(
                name: "fk_office_bank_acc_ref_office_fk_officebankacc_refoffice",
                table: "office_bank_acc");

            migrationBuilder.DropForeignKey(
                name: "fk_oth_trx_d_oth_trx_h_fk_othtrxd_othtrxh",
                table: "oth_trx_d");

            migrationBuilder.DropForeignKey(
                name: "fk_oth_trx_d_ref_office_fk_othtrxd_refoffice",
                table: "oth_trx_d");

            migrationBuilder.DropForeignKey(
                name: "fk_oth_trx_d_ref_payment_alloc_fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d");

            migrationBuilder.DropForeignKey(
                name: "fk_oth_trx_h_office_bank_acc_fk_othtrxh_officebankacc",
                table: "oth_trx_h");

            migrationBuilder.DropForeignKey(
                name: "fk_oth_trx_h_ref_curr_fk_othtrxh_refcurr",
                table: "oth_trx_h");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_h_fk_othtrxh_officebankacc",
                table: "oth_trx_h");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_h_fk_othtrxh_refcurr",
                table: "oth_trx_h");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_d_fk_othtrxd_othtrxh",
                table: "oth_trx_d");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_d_fk_othtrxd_refoffice",
                table: "oth_trx_d");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_d_fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d");

            migrationBuilder.DropIndex(
                name: "ix_office_bank_acc_fk_officebankacc_refbank",
                table: "office_bank_acc");

            migrationBuilder.DropIndex(
                name: "ix_office_bank_acc_fk_officebankacc_refcurr",
                table: "office_bank_acc");

            migrationBuilder.DropIndex(
                name: "ix_office_bank_acc_fk_officebankacc_refoffice",
                table: "office_bank_acc");

            migrationBuilder.DropColumn(
                name: "fk_othtrxh_officebankacc",
                table: "oth_trx_h");

            migrationBuilder.DropColumn(
                name: "fk_othtrxh_refcurr",
                table: "oth_trx_h");

            migrationBuilder.DropColumn(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d");

            migrationBuilder.DropColumn(
                name: "fk_othtrxd_refoffice",
                table: "oth_trx_d");

            migrationBuilder.DropColumn(
                name: "fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d");

            migrationBuilder.DropColumn(
                name: "fk_officebankacc_refbank",
                table: "office_bank_acc");

            migrationBuilder.DropColumn(
                name: "fk_officebankacc_refcurr",
                table: "office_bank_acc");

            migrationBuilder.DropColumn(
                name: "fk_officebankacc_refoffice",
                table: "office_bank_acc");

            migrationBuilder.AlterColumn<long>(
                name: "oth_trx_d_id",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_h_office_bank_acc_id",
                table: "oth_trx_h",
                column: "office_bank_acc_id");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_h_ref_curr_id",
                table: "oth_trx_h",
                column: "ref_curr_id");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_d_ref_office_id",
                table: "oth_trx_d",
                column: "ref_office_id");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_d_ref_payment_alloc_id",
                table: "oth_trx_d",
                column: "ref_payment_alloc_id");

            migrationBuilder.CreateIndex(
                name: "ix_office_bank_acc_ref_bank_id",
                table: "office_bank_acc",
                column: "ref_bank_id");

            migrationBuilder.CreateIndex(
                name: "ix_office_bank_acc_ref_curr_id",
                table: "office_bank_acc",
                column: "ref_curr_id");

            migrationBuilder.CreateIndex(
                name: "ix_office_bank_acc_ref_office_id",
                table: "office_bank_acc",
                column: "ref_office_id");

            migrationBuilder.AddForeignKey(
                name: "fk_officebankacc_refbank",
                table: "office_bank_acc",
                column: "ref_bank_id",
                principalTable: "ref_bank",
                principalColumn: "ref_bank_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_officebankacc_refcurr",
                table: "office_bank_acc",
                column: "ref_curr_id",
                principalTable: "ref_curr",
                principalColumn: "ref_curr_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_officebankacc_refoffice",
                table: "office_bank_acc",
                column: "ref_office_id",
                principalTable: "ref_office",
                principalColumn: "ref_office_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d",
                column: "oth_trx_d_id",
                principalTable: "oth_trx_h",
                principalColumn: "oth_trx_h_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxd_refoffice",
                table: "oth_trx_d",
                column: "ref_office_id",
                principalTable: "ref_office",
                principalColumn: "ref_office_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d",
                column: "ref_payment_alloc_id",
                principalTable: "ref_payment_alloc",
                principalColumn: "ref_payment_alloc_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxh_officebankacc",
                table: "oth_trx_h",
                column: "office_bank_acc_id",
                principalTable: "office_bank_acc",
                principalColumn: "office_bank_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxh_refcurr",
                table: "oth_trx_h",
                column: "ref_curr_id",
                principalTable: "ref_curr",
                principalColumn: "ref_curr_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_officebankacc_refbank",
                table: "office_bank_acc");

            migrationBuilder.DropForeignKey(
                name: "fk_officebankacc_refcurr",
                table: "office_bank_acc");

            migrationBuilder.DropForeignKey(
                name: "fk_officebankacc_refoffice",
                table: "office_bank_acc");

            migrationBuilder.DropForeignKey(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d");

            migrationBuilder.DropForeignKey(
                name: "fk_othtrxd_refoffice",
                table: "oth_trx_d");

            migrationBuilder.DropForeignKey(
                name: "fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d");

            migrationBuilder.DropForeignKey(
                name: "fk_othtrxh_officebankacc",
                table: "oth_trx_h");

            migrationBuilder.DropForeignKey(
                name: "fk_othtrxh_refcurr",
                table: "oth_trx_h");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_h_office_bank_acc_id",
                table: "oth_trx_h");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_h_ref_curr_id",
                table: "oth_trx_h");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_d_ref_office_id",
                table: "oth_trx_d");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_d_ref_payment_alloc_id",
                table: "oth_trx_d");

            migrationBuilder.DropIndex(
                name: "ix_office_bank_acc_ref_bank_id",
                table: "office_bank_acc");

            migrationBuilder.DropIndex(
                name: "ix_office_bank_acc_ref_curr_id",
                table: "office_bank_acc");

            migrationBuilder.DropIndex(
                name: "ix_office_bank_acc_ref_office_id",
                table: "office_bank_acc");

            migrationBuilder.AddColumn<long>(
                name: "fk_othtrxh_officebankacc",
                table: "oth_trx_h",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "fk_othtrxh_refcurr",
                table: "oth_trx_h",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<long>(
                name: "oth_trx_d_id",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<long>(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "fk_othtrxd_refoffice",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "fk_officebankacc_refbank",
                table: "office_bank_acc",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "fk_officebankacc_refcurr",
                table: "office_bank_acc",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "fk_officebankacc_refoffice",
                table: "office_bank_acc",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_h_fk_othtrxh_officebankacc",
                table: "oth_trx_h",
                column: "fk_othtrxh_officebankacc");

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_h_fk_othtrxh_refcurr",
                table: "oth_trx_h",
                column: "fk_othtrxh_refcurr");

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

            migrationBuilder.AddForeignKey(
                name: "fk_office_bank_acc_ref_bank_fk_officebankacc_refbank",
                table: "office_bank_acc",
                column: "fk_officebankacc_refbank",
                principalTable: "ref_bank",
                principalColumn: "ref_bank_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_office_bank_acc_ref_curr_fk_officebankacc_refcurr",
                table: "office_bank_acc",
                column: "fk_officebankacc_refcurr",
                principalTable: "ref_curr",
                principalColumn: "ref_curr_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_office_bank_acc_ref_office_fk_officebankacc_refoffice",
                table: "office_bank_acc",
                column: "fk_officebankacc_refoffice",
                principalTable: "ref_office",
                principalColumn: "ref_office_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_oth_trx_d_oth_trx_h_fk_othtrxd_othtrxh",
                table: "oth_trx_d",
                column: "fk_othtrxd_othtrxh",
                principalTable: "oth_trx_h",
                principalColumn: "oth_trx_h_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_oth_trx_d_ref_office_fk_othtrxd_refoffice",
                table: "oth_trx_d",
                column: "fk_othtrxd_refoffice",
                principalTable: "ref_office",
                principalColumn: "ref_office_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_oth_trx_d_ref_payment_alloc_fk_othtrxd_refpaymentalloc",
                table: "oth_trx_d",
                column: "fk_othtrxd_refpaymentalloc",
                principalTable: "ref_payment_alloc",
                principalColumn: "ref_payment_alloc_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_oth_trx_h_office_bank_acc_fk_othtrxh_officebankacc",
                table: "oth_trx_h",
                column: "fk_othtrxh_officebankacc",
                principalTable: "office_bank_acc",
                principalColumn: "office_bank_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_oth_trx_h_ref_curr_fk_othtrxh_refcurr",
                table: "oth_trx_h",
                column: "fk_othtrxh_refcurr",
                principalTable: "ref_curr",
                principalColumn: "ref_curr_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
