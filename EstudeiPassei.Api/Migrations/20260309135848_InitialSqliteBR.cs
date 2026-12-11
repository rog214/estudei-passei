using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstudeiPassei.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqliteBR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EspacosTrabalho",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    ProprietarioId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EspacosTrabalho", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EspacosTrabalho_Usuarios_ProprietarioId",
                        column: x => x.ProprietarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Paginas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    Conteudo = table.Column<string>(type: "TEXT", nullable: false),
                    EspacoTrabalhoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paginas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paginas_EspacosTrabalho_EspacoTrabalhoId",
                        column: x => x.EspacoTrabalhoId,
                        principalTable: "EspacosTrabalho",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartoesMemoria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Frente = table.Column<string>(type: "TEXT", nullable: false),
                    Verso = table.Column<string>(type: "TEXT", nullable: false),
                    ProximaRevisao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    FatorPausa = table.Column<int>(type: "INTEGER", nullable: false),
                    Repeticoes = table.Column<int>(type: "INTEGER", nullable: false),
                    Intervalo = table.Column<int>(type: "INTEGER", nullable: false),
                    PaginaId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartoesMemoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartoesMemoria_Paginas_PaginaId",
                        column: x => x.PaginaId,
                        principalTable: "Paginas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tarefas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", nullable: false),
                    Concluida = table.Column<bool>(type: "INTEGER", nullable: false),
                    PaginaId = table.Column<Guid>(type: "TEXT", nullable: true),
                    EspacoTrabalhoId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarefas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tarefas_EspacosTrabalho_EspacoTrabalhoId",
                        column: x => x.EspacoTrabalhoId,
                        principalTable: "EspacosTrabalho",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tarefas_Paginas_PaginaId",
                        column: x => x.PaginaId,
                        principalTable: "Paginas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "SessoesTempo",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    HoraInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HoraFim = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DuracaoMinutos = table.Column<int>(type: "INTEGER", nullable: false),
                    TarefaId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessoesTempo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessoesTempo_Tarefas_TarefaId",
                        column: x => x.TarefaId,
                        principalTable: "Tarefas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartoesMemoria_PaginaId",
                table: "CartoesMemoria",
                column: "PaginaId");

            migrationBuilder.CreateIndex(
                name: "IX_EspacosTrabalho_ProprietarioId",
                table: "EspacosTrabalho",
                column: "ProprietarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Paginas_EspacoTrabalhoId",
                table: "Paginas",
                column: "EspacoTrabalhoId");

            migrationBuilder.CreateIndex(
                name: "IX_SessoesTempo_TarefaId",
                table: "SessoesTempo",
                column: "TarefaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefas_EspacoTrabalhoId",
                table: "Tarefas",
                column: "EspacoTrabalhoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tarefas_PaginaId",
                table: "Tarefas",
                column: "PaginaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartoesMemoria");

            migrationBuilder.DropTable(
                name: "SessoesTempo");

            migrationBuilder.DropTable(
                name: "Tarefas");

            migrationBuilder.DropTable(
                name: "Paginas");

            migrationBuilder.DropTable(
                name: "EspacosTrabalho");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
