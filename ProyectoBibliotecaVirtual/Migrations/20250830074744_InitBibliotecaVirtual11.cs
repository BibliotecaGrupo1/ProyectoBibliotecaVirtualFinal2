using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoBibliotecaVirtual.Migrations
{
    /// <inheritdoc />
    public partial class InitBibliotecaVirtual11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SesionUsuarioId",
                table: "LIBROS",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LOGROS",
                columns: table => new
                {
                    ID_LOGRO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE_LOGRO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DESCRIPCION = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    MEDALLA_ASOCIADA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TIPO_LOGRO = table.Column<int>(type: "int", nullable: false),
                    META = table.Column<int>(type: "int", nullable: false),
                    SesionUsuarioId = table.Column<int>(type: "int", nullable: true),
                    SesionUsuarioId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOGROS", x => x.ID_LOGRO);
                    table.ForeignKey(
                        name: "FK_LOGROS_SESION_USUARIOS_SesionUsuarioId",
                        column: x => x.SesionUsuarioId,
                        principalTable: "SESION_USUARIOS",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_LOGROS_SESION_USUARIOS_SesionUsuarioId1",
                        column: x => x.SesionUsuarioId1,
                        principalTable: "SESION_USUARIOS",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_LIBROS_SesionUsuarioId",
                table: "LIBROS",
                column: "SesionUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_LOGROS_SesionUsuarioId",
                table: "LOGROS",
                column: "SesionUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_LOGROS_SesionUsuarioId1",
                table: "LOGROS",
                column: "SesionUsuarioId1");

            migrationBuilder.AddForeignKey(
                name: "FK_LIBROS_SESION_USUARIOS_SesionUsuarioId",
                table: "LIBROS",
                column: "SesionUsuarioId",
                principalTable: "SESION_USUARIOS",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LIBROS_SESION_USUARIOS_SesionUsuarioId",
                table: "LIBROS");

            migrationBuilder.DropTable(
                name: "LOGROS");

            migrationBuilder.DropIndex(
                name: "IX_LIBROS_SesionUsuarioId",
                table: "LIBROS");

            migrationBuilder.DropColumn(
                name: "SesionUsuarioId",
                table: "LIBROS");
        }
    }
}
