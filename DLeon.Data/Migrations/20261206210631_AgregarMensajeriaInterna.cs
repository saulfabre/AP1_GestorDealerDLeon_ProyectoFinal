using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLeon.Data.Migrations;

/// <inheritdoc />
public partial class _20261206210631_AgregarMensajeriaInterna : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImagenPerfil",
            table: "AspNetUsers",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.CreateTable(
            name: "Conversaciones",
            columns: table => new
            {
                ConversacionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClavePrivada = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                CreadaEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Conversaciones", x => x.ConversacionId);
            });

        migrationBuilder.CreateTable(
            name: "MensajesChat",
            columns: table => new
            {
                MensajeChatId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ConversacionId = table.Column<int>(type: "int", nullable: false),
                RemitenteId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Contenido = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                EnviadoEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MensajesChat", x => x.MensajeChatId);
                table.ForeignKey(
                    name: "FK_MensajesChat_AspNetUsers_RemitenteId",
                    column: x => x.RemitenteId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MensajesChat_Conversaciones_ConversacionId",
                    column: x => x.ConversacionId,
                    principalTable: "Conversaciones",
                    principalColumn: "ConversacionId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ParticipantesConversacion",
            columns: table => new
            {
                ParticipanteConversacionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ConversacionId = table.Column<int>(type: "int", nullable: false),
                UsuarioId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LeidoHastaUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ParticipantesConversacion", x => x.ParticipanteConversacionId);
                table.ForeignKey(
                    name: "FK_ParticipantesConversacion_AspNetUsers_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ParticipantesConversacion_Conversaciones_ConversacionId",
                    column: x => x.ConversacionId,
                    principalTable: "Conversaciones",
                    principalColumn: "ConversacionId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Conversaciones_ClavePrivada",
            table: "Conversaciones",
            column: "ClavePrivada",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MensajesChat_ConversacionId_EnviadoEnUtc",
            table: "MensajesChat",
            columns: new[] { "ConversacionId", "EnviadoEnUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_MensajesChat_RemitenteId",
            table: "MensajesChat",
            column: "RemitenteId");

        migrationBuilder.CreateIndex(
            name: "IX_ParticipantesConversacion_ConversacionId_UsuarioId",
            table: "ParticipantesConversacion",
            columns: new[] { "ConversacionId", "UsuarioId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ParticipantesConversacion_UsuarioId",
            table: "ParticipantesConversacion",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MensajesChat");

        migrationBuilder.DropTable(
            name: "ParticipantesConversacion");

        migrationBuilder.DropTable(
            name: "Conversaciones");

        migrationBuilder.DropColumn(
            name: "ImagenPerfil",
            table: "AspNetUsers");
    }
}
