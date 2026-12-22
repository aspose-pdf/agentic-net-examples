// Add File Attachment to PDF and List Embedded Files
//
// Demonstrates how to open a PDF, attach a file using a FileSpecification, enumerate all embedded
// files, and save the updated document.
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
        const string attachmentFile = "attachment.txt";
        const string outputPdf = "output.pdf";

        // Verify input files exist.
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(attachmentFile))
        {
            Console.Error.WriteLine($"Attachment file not found: {attachmentFile}");
            return;
        }

        // Load the PDF using the high‑level Document API.
        using (var pdf = new Document(inputPdf))
        {
            // Create a file specification for the attachment.
            var fileSpec = new FileSpecification(Path.GetFileName(attachmentFile), "Sample attachment")
            {
                // The file contents are supplied as a stream.
                Contents = new MemoryStream(File.ReadAllBytes(attachmentFile))
            };
            // Add the attachment to the PDF.
            pdf.EmbeddedFiles.Add(fileSpec);

            // Enumerate and display all embedded files.
            Console.WriteLine("Embedded files in the PDF:");
            foreach (var ef in pdf.EmbeddedFiles)
            {
                Console.WriteLine($"- {ef.Name}");
            }

            // Save the modified PDF.
            pdf.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved with attachment to '{outputPdf}'.");
    }
}
