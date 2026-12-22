// Add File Attachment to PDF using Aspose.Pdf
//
// Shows how to load a PDF, create a FileSpecification from a stream, add it to the document's
// EmbeddedFiles collection, and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output_with_attachment.pdf";
        const string attachmentPath = "attachment.txt";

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

        // Load the PDF using the high‑level Document API (PdfContentEditor does not expose AddAttachment)
        Document pdf = new Document(inputPdfPath);

        // Create a FileSpecification for the attachment. The file data is read into a MemoryStream.
        using (FileStream attachmentStream = File.OpenRead(attachmentPath))
        using (MemoryStream ms = new MemoryStream())
        {
            attachmentStream.CopyTo(ms);
            ms.Position = 0; // reset stream position

            var fileSpec = new FileSpecification(Path.GetFileName(attachmentPath), "Attachment added via Aspose.Pdf")
            {
                // The file content is supplied via the Contents property as a stream.
                Contents = ms
            };

            // Add the attachment to the PDF's EmbeddedFiles collection.
            pdf.EmbeddedFiles.Add(fileSpec);
        }

        // Save the updated PDF.
        pdf.Save(outputPdfPath);

        Console.WriteLine($"PDF saved with attachment: {outputPdfPath}");
    }
}
