// Add Attachment to PDF from Stream and Verify Embedded Files
//
// Demonstrates how to embed a file into a PDF using a memory stream, set a custom description, save
// the document, and then enumerate the embedded files to verify the attachment.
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
        const string outputPdfPath = "output_with_attachment.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Prepare a stream containing the attachment data.
        byte[] attachmentData = System.Text.Encoding.UTF8.GetBytes("Sample attachment content");
        using (MemoryStream attachmentStream = new MemoryStream(attachmentData))
        {
            // Open the PDF document.
            using (Document doc = new Document(inputPdfPath))
            {
                // Create a FileSpecification from the stream, set its description, and add it to the document.
                var fileSpec = new FileSpecification(attachmentStream, "sample.txt", "This is a custom description for the attachment.");
                doc.EmbeddedFiles.Add(fileSpec);

                // Save the modified PDF.
                doc.Save(outputPdfPath);
            }
        }

        // Re‑open the saved PDF to verify the embedded files.
        using (Document verifyDoc = new Document(outputPdfPath))
        {
            Console.WriteLine("Embedded files in the PDF:");
            foreach (FileSpecification spec in verifyDoc.EmbeddedFiles)
            {
                Console.WriteLine($"- Name: {spec.Name}");
                Console.WriteLine($"  Description: {spec.Description}");
                long size = spec.Params != null ? spec.Params.Size : 0;
                Console.WriteLine($"  Size (bytes): {size}");
            }
        }
    }
}
