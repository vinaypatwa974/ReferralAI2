using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentProcessingService_Infra.Migrations
{
    /// <inheritdoc />
    public partial class RemoveattachmentIdfrompdfProcessingResulttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_pdf_processing_results_GmailMessageId_AttachmentId",
                table: "pdf_processing_results");

            migrationBuilder.DropColumn(
                name: "AttachmentId",
                table: "pdf_processing_results");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AttachmentId",
                table: "pdf_processing_results",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_pdf_processing_results_GmailMessageId_AttachmentId",
                table: "pdf_processing_results",
                columns: new[] { "GmailMessageId", "AttachmentId" },
                unique: true);
        }
    }
}
