using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrypticNotes.Migrations
{
    /// <inheritdoc />
    public partial class AddSelfDestructToNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DeleteAfterRead",
                table: "Notes",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpirationDate",
                table: "Notes",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleteAfterRead",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "ExpirationDate",
                table: "Notes");
        }
    }
}
