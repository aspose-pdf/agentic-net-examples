// Add Stream Attachment to PDF and List Embedded Files
//
// Demonstrates how to embed a file from a memory stream into a PDF using Aspose.Pdf, enumerate the
// embedded files, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output_with_attachment.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPdfPath);

        // Create a sample attachment in memory
        byte[] attachmentData = Encoding.UTF8.GetBytes("This is a sample attachment.");
        using (MemoryStream attachmentStream = new MemoryStream(attachmentData))
        {
            // Build a FileSpecification from the stream, file name and description
            var fileSpec = new FileSpecification(attachmentStream, "sample.txt", "Sample text file attachment")
            {
                // Optional: set the MIME type of the attachment
                MIMEType = "text/plain"
            };

            // Add the attachment to the PDF's EmbeddedFiles collection
            pdf.EmbeddedFiles.Add(fileSpec);
        }

        // Enumerate all embedded files in the PDF
        Console.WriteLine($"Embedded files count: {pdf.EmbeddedFiles.Count}");
        foreach (FileSpecification fs in pdf.EmbeddedFiles)
        {
            Console.WriteLine($"Name: {fs.Name}");
            Console.WriteLine($"Description: {fs.Description}");

            long size = 0;
            // Preferred way – size is stored in Params.Size when available
            if (fs.Params != null && fs.Params.Size != null)
            {
                size = (long)fs.Params.Size;
            }
            // Fallback – read the Contents stream to determine size
            else if (fs.Contents != null)
            {
                using (var ms = new MemoryStream())
                {
                    fs.Contents.CopyTo(ms);
                    size = ms.Length;
                }
            }
            Console.WriteLine($"Size (bytes): {size}");
            Console.WriteLine(new string('-', 30));
        }

        // Save the modified PDF
        pdf.Save(outputPdfPath);
        Console.WriteLine($"PDF saved with attachment to '{outputPdfPath}'.");
    }
}
