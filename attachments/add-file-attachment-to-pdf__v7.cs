// Add File Attachment to PDF
//
// Demonstrates how to open an existing PDF, embed a file as an attachment with a description, and
// save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string attachmentPath = "attachment.txt";
        const string outputPdfPath = "output.pdf";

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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a FileSpecification for the attachment (description passed via constructor)
            var fileSpec = new FileSpecification(attachmentPath, "Sample attachment added via Aspose.Pdf");
            // Optional: set the modification date of the embedded file
            fileSpec.Params.ModDate = DateTime.UtcNow;

            // Add the file specification to the document's EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the updated PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with attachment: {outputPdfPath}");
    }
}
