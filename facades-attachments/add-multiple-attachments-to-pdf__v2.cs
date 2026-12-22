// Add Multiple Attachments to PDF
//
// Loads a PDF, embeds several files as attachments, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "attachedMultiple.pdf";

        // Ensure the source PDF exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Files to be attached
        string[] attachments = { "attachment1.txt", "attachment2.jpg" };

        // Verify each attachment exists
        foreach (var file in attachments)
        {
            if (!File.Exists(file))
            {
                Console.Error.WriteLine($"Attachment not found: {file}");
                return;
            }
        }

        // Load the PDF document using the high‑level Document API
        Document pdf = new Document(sourcePath);

        // Add each attachment as an embedded file
        foreach (var file in attachments)
        {
            var fileSpec = new FileSpecification(Path.GetFileName(file), "Attachment")
            {
                Contents = new MemoryStream(File.ReadAllBytes(file))
            };
            pdf.EmbeddedFiles.Add(fileSpec);
        }

        // Save the PDF with the added attachments
        pdf.Save(outputPath);

        Console.WriteLine($"Attachments added and saved to '{outputPath}'.");
    }
}
