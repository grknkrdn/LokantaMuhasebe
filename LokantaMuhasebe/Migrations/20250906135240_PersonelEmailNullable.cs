using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LokantaMuhasebe.Migrations
{
    /// <inheritdoc />
    public partial class PersonelEmailNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Kullanicilar",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
        
    }
}
