// Add File Attachment to PDF using Aspose.Pdf
//
// Shows how to embed an external file into a PDF document and save the modified PDF with
// Aspose.Pdf.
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
        const string attachmentPath = "attachment.txt";
        const string outputPath = "attached.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePath}");
            return;
        }

        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        // Load the PDF with the high‑level Document API.
        Document pdf = new Document(sourcePath);

        // Create a file specification for the attachment.
        var fileSpec = new FileSpecification(
            Path.GetFileName(attachmentPath),          // display name in the attachment list
            "File attached via Aspose.Pdf")          // optional description
        {
            // The file content must be provided as a stream.
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath))
        };

        // Add the file specification to the PDF's embedded files collection.
        pdf.EmbeddedFiles.Add(fileSpec);

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Attachment added successfully. Saved to '{outputPath}'.");
    }
}
