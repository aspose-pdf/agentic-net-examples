// Add File Attachment to PDF Using Aspose.Pdf
//
// Demonstrates loading a PDF, creating a file specification from a stream, attaching it to the
// document's embedded files collection, and saving the updated PDF.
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
        const string attachmentPath = "attachment.txt";
        const string outputPdf = "output.pdf";
        const string attachmentDescription = "Sample attachment description";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachmentPath))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentPath}");
            return;
        }

        // Load the PDF using the high‑level Document API
        Document pdf = new Document(inputPdf);

        // Create a file specification for the attachment
        var fileSpec = new FileSpecification(Path.GetFileName(attachmentPath), attachmentDescription)
        {
            // Load the attachment content into a memory stream
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath))
        };

        // Add the attachment to the PDF's embedded files collection
        pdf.EmbeddedFiles.Add(fileSpec);

        // Save the modified PDF
        pdf.Save(outputPdf);

        Console.WriteLine($"PDF saved with attachment to '{outputPdf}'.");
    }
}
