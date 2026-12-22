// Add and Remove File Attachments in a PDF
//
// Demonstrates loading a PDF, attaching multiple files using FileSpecification, removing all
// embedded attachments, and saving the final document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";

        // Files to attach
        string[] attachments = { "file1.txt", "image1.jpg", "doc1.docx" };

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        foreach (var att in attachments)
        {
            if (!File.Exists(att))
            {
                Console.Error.WriteLine($"Attachment not found: {att}");
                return;
            }
        }

        // Load the PDF
        Document pdf = new Document(inputPdf);

        // Add three attachments
        foreach (var att in attachments)
        {
            var fileSpec = new FileSpecification(Path.GetFileName(att), "Sample attachment")
            {
                // The file content is stored in a memory stream
                Contents = new MemoryStream(File.ReadAllBytes(att))
            };
            pdf.EmbeddedFiles.Add(fileSpec);
        }

        // Delete all attachments that were just added (or any existing ones)
        if (pdf.EmbeddedFiles != null && pdf.EmbeddedFiles.Count > 0)
        {
            // EmbeddedFileCollection uses 1‑based indexing, so iterate backwards
            for (int i = pdf.EmbeddedFiles.Count; i >= 1; i--)
            {
                var fileSpec = pdf.EmbeddedFiles[i];
                if (fileSpec != null && !string.IsNullOrEmpty(fileSpec.Name))
                {
                    pdf.EmbeddedFiles.Delete(fileSpec.Name);
                }
            }
        }

        // Save the final PDF
        pdf.Save(outputPdf);

        Console.WriteLine($"Final PDF saved to '{outputPdf}'.");
    }
}
