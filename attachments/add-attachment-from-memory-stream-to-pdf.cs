// Add Attachment to PDF from Memory Stream
//
// Demonstrates loading a PDF, creating a file attachment from a memory stream, adding it to the
// document's EmbeddedFiles collection, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for input and output PDFs
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";

        // Verify the input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Example data to attach – replace with your own byte array or stream source
        byte[] attachmentData = System.Text.Encoding.UTF8.GetBytes("Sample attachment content");
        const string attachmentName = "SampleAttachment.txt";

        // Load the PDF, add the attachment, and save the updated document
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a memory stream for the attachment data
            using (MemoryStream ms = new MemoryStream(attachmentData))
            {
                // Create a FileSpecification from the stream, give it a name and a description
                var fileSpec = new FileSpecification(ms, attachmentName, "Sample attachment");
                // Optional: set MIME type for better identification
                fileSpec.MIMEType = "text/plain";

                // Add the file specification to the document's EmbeddedFiles collection
                doc.EmbeddedFiles.Add(fileSpec);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Attachment added and PDF saved to '{outputPdfPath}'.");
    }
}
