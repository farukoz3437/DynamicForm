using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DynamicForm.Migrations
{
    /// <inheritdoc />
    public partial class fileandckeditor_added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EditorContent",
                table: "FormFields",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "FormFields",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EditorContent",
                table: "FormFields");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "FormFields");
        }
    }
}
