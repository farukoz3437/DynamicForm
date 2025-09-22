using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DynamicForm.Migrations
{
    /// <inheritdoc />
    public partial class isrequired_added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRequired",
                table: "FormFields",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRequired",
                table: "FormFields");
        }
    }
}
