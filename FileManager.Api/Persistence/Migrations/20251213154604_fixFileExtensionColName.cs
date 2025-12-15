using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileManager.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class fixFileExtensionColName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileExtention",
                table: "Files",
                newName: "FileExtension");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FileExtension",
                table: "Files",
                newName: "FileExtention");
        }
    }
}
