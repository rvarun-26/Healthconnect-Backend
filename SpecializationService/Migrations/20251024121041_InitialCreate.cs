using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SpecializationService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "specialization",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_specialization", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "specialization",
                columns: new[] { "Id", "ImageUrl", "Name" },
                values: new object[,]
                {
                    { 1, "https://tse2.mm.bing.net/th/id/OIP.ilm146UswuRHW8K4lm049AHaEK?w=272&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3", "Cardiology" },
                    { 2, "https://tse2.mm.bing.net/th/id/OIP.sMy86_p-Z55WXrpLA7b-_AHaE8?w=302&h=201&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3", "Dermatology" },
                    { 3, "https://tse4.mm.bing.net/th/id/OIP.wSRR9jauAt5d_zeQbML5aAHaDH?w=208&h=140&c=6&r=0&o=7&dpr=1.5&pid=1.7&rm=3", "Orthopedics" },
                    { 4, "https://tse3.mm.bing.net/th/id/OIP.lY2bPuvD7BMzjptSktaZeAHaG1?w=188&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3", "Pediatrics" },
                    { 5, "https://tse1.mm.bing.net/th/id/OIP.rATubpZLtA7rrlwtxshpvgHaFj?w=181&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3", "Neurology" },
                    { 6, "https://tse4.mm.bing.net/th/id/OIP.Q_jRyCyNBOKCpwdasXKsFQHaEK?w=280&h=180&c=7&r=0&o=7&dpr=1.5&pid=1.7&rm=3", "Dentist" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "specialization");
        }
    }
}
