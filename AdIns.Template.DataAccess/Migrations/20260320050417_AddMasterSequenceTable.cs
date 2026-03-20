using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterSequenceTable : Migration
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
                    master_seq_code = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "master_sequence");
        }
    }
}
