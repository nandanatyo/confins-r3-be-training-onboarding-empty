using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "book",
                columns: table => new
                {
                    book_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    book_title = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    book_author_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    book_publisher = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    book_category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    stock_available = table.Column<int>(type: "integer", nullable: false),
                    publish_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_book", x => x.book_id);
                });

            migrationBuilder.CreateTable(
                name: "loan_header",
                columns: table => new
                {
                    loan_header_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    loan_no = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    borrower_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    loan_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    loan_due_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    return_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    fine_amount = table.Column<int>(type: "integer", nullable: true),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_loan_header", x => x.loan_header_id);
                });

            migrationBuilder.CreateTable(
                name: "loan_detail",
                columns: table => new
                {
                    loan_detail_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    loan_header_id = table.Column<long>(type: "bigint", nullable: false),
                    book_id = table.Column<long>(type: "bigint", nullable: false),
                    usr_crt = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    usr_upd = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    dtm_crt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    dtm_upd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    integrity_value = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_loan_detail", x => x.loan_detail_id);
                    table.ForeignKey(
                        name: "fk_loan_detail_book_book_id",
                        column: x => x.book_id,
                        principalTable: "book",
                        principalColumn: "book_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_loan_detail_loan_header_loan_header_id",
                        column: x => x.loan_header_id,
                        principalTable: "loan_header",
                        principalColumn: "loan_header_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_loan_detail_book_id",
                table: "loan_detail",
                column: "book_id");

            migrationBuilder.CreateIndex(
                name: "ix_loan_detail_loan_header_id",
                table: "loan_detail",
                column: "loan_header_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "loan_detail");

            migrationBuilder.DropTable(
                name: "book");

            migrationBuilder.DropTable(
                name: "loan_header");
        }
    }
}
