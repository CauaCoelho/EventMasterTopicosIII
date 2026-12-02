using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventMaster.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizadorLocalCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaEventoId",
                table: "Eventos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LocalEventoId",
                table: "Eventos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OrganizadorId",
                table: "Eventos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CategoriasEvento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasEvento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocaisEvento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Logradouro = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Complemento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Bairro = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    CEP = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Capacidade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocaisEvento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Organizadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organizadores", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_CategoriaEventoId",
                table: "Eventos",
                column: "CategoriaEventoId");

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_LocalEventoId",
                table: "Eventos",
                column: "LocalEventoId");

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_OrganizadorId",
                table: "Eventos",
                column: "OrganizadorId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasEvento_Nome",
                table: "CategoriasEvento",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organizadores_Email",
                table: "Organizadores",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Eventos_CategoriasEvento_CategoriaEventoId",
                table: "Eventos",
                column: "CategoriaEventoId",
                principalTable: "CategoriasEvento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Eventos_LocaisEvento_LocalEventoId",
                table: "Eventos",
                column: "LocalEventoId",
                principalTable: "LocaisEvento",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Eventos_Organizadores_OrganizadorId",
                table: "Eventos",
                column: "OrganizadorId",
                principalTable: "Organizadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Eventos_CategoriasEvento_CategoriaEventoId",
                table: "Eventos");

            migrationBuilder.DropForeignKey(
                name: "FK_Eventos_LocaisEvento_LocalEventoId",
                table: "Eventos");

            migrationBuilder.DropForeignKey(
                name: "FK_Eventos_Organizadores_OrganizadorId",
                table: "Eventos");

            migrationBuilder.DropTable(
                name: "CategoriasEvento");

            migrationBuilder.DropTable(
                name: "LocaisEvento");

            migrationBuilder.DropTable(
                name: "Organizadores");

            migrationBuilder.DropIndex(
                name: "IX_Eventos_CategoriaEventoId",
                table: "Eventos");

            migrationBuilder.DropIndex(
                name: "IX_Eventos_LocalEventoId",
                table: "Eventos");

            migrationBuilder.DropIndex(
                name: "IX_Eventos_OrganizadorId",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "CategoriaEventoId",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "LocalEventoId",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "OrganizadorId",
                table: "Eventos");
        }
    }
}
