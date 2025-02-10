using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseTemplate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "ix_room_connected_room_id",
                table: "room",
                newName: "ix_room_parent");

            migrationBuilder.AlterColumn<long>(
                name: "connected_room_id",
                table: "room",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "id_no",
                table: "guest",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "id_no",
                table: "guest");

            migrationBuilder.RenameIndex(
                name: "ix_room_parent",
                table: "room",
                newName: "ix_room_connected_room_id");

            migrationBuilder.AlterColumn<long>(
                name: "connected_room_id",
                table: "room",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
