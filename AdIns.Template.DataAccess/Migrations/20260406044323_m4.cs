using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d");

            migrationBuilder.AlterColumn<long>(
                name: "oth_trx_d_id",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateIndex(
                name: "ix_oth_trx_d_oth_trx_h_id",
                table: "oth_trx_d",
                column: "oth_trx_h_id");

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d",
                column: "oth_trx_h_id",
                principalTable: "oth_trx_h",
                principalColumn: "oth_trx_h_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d");

            migrationBuilder.DropIndex(
                name: "ix_oth_trx_d_oth_trx_h_id",
                table: "oth_trx_d");

            migrationBuilder.AlterColumn<long>(
                name: "oth_trx_d_id",
                table: "oth_trx_d",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddForeignKey(
                name: "fk_othtrxd_othtrxh",
                table: "oth_trx_d",
                column: "oth_trx_d_id",
                principalTable: "oth_trx_h",
                principalColumn: "oth_trx_h_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
