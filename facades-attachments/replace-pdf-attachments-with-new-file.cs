// Remove Existing Attachments and Add a New File Attachment
//
// Loads a PDF, deletes all embedded file attachments, adds a new attachment, and saves the updated
// document using PdfContentEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfContentEditor lives here

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output.pdf";
        const string attachmentPath = "attachment.txt";
        const string attachmentDesc = "Sample attachment";

        // Validate required files
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        // Load the PDF using the high‑level Document API
        Document pdf = new Document(inputPdfPath);

        // Bind the document to PdfContentEditor (required by the task)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(pdf); // alternatively: editor.BindPdf(inputPdfPath);

        // ------------------------------------------------------------
        // Remove all existing file attachments (if any)
        // EmbeddedFileCollection uses 1‑based indexing and provides a Delete(name) method.
        // There is no Clear() method, so we delete each entry individually.
        // ------------------------------------------------------------
        if (pdf.EmbeddedFiles != null && pdf.EmbeddedFiles.Count > 0)
        {
            for (int i = pdf.EmbeddedFiles.Count; i >= 1; i--)
            {
                FileSpecification spec = pdf.EmbeddedFiles[i];
                if (spec != null && !string.IsNullOrEmpty(spec.Name))
                {
                    pdf.EmbeddedFiles.Delete(spec.Name);
                }
            }
        }

        // ------------------------------------------------------------
        // Add the new attachment
        // ------------------------------------------------------------
        var fileSpec = new FileSpecification(Path.GetFileName(attachmentPath), attachmentDesc)
        {
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath))
        };
        pdf.EmbeddedFiles.Add(fileSpec);

        // Save the modified PDF via the editor (ensures any editor‑related state is persisted)
        editor.Save(outputPdfPath);

        Console.WriteLine($"PDF processed and saved to '{outputPdfPath}'.");
    }
}
