using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceAdvice.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEngineSegment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Segment",
                table: "Engines",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Segment",
                table: "Engines");
        }
    }
}
