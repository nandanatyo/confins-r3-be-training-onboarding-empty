using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdIns.Template.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_room_connected_room_id",
                table: "room",
                column: "connected_room_id");

            migrationBuilder.AddForeignKey(
                name: "fk_room_parent",
                table: "room",
                column: "connected_room_id",
                principalTable: "room",
                principalColumn: "room_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_room_parent",
                table: "room");

            migrationBuilder.DropIndex(
                name: "ix_room_connected_room_id",
                table: "room");
        }
    }
}
