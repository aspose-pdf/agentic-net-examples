// Delete Existing Attachments and Add a Stream Attachment to PDF
//
// The example loads a PDF, removes all embedded file attachments, creates a new attachment from a
// memory stream, adds it to the document, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // Remove all existing embedded file attachments
        if (pdf.EmbeddedFiles != null && pdf.EmbeddedFiles.Count > 0)
        {
            // EmbeddedFileCollection does not have Clear(); use Delete() to remove all items
            pdf.EmbeddedFiles.Delete();
        }

        // Prepare a new attachment as a memory stream
        byte[] attachmentData = System.Text.Encoding.UTF8.GetBytes("This is a sample attachment.");
        using (MemoryStream ms = new MemoryStream(attachmentData))
        {
            // Create a FileSpecification for the attachment and assign the stream as its contents
            var fileSpec = new FileSpecification("sample.txt", "Sample attachment")
            {
                Contents = ms
            };
            // Add the attachment to the PDF
            pdf.EmbeddedFiles.Add(fileSpec);
        }

        // Save the modified PDF
        pdf.Save(outputPath);
        Console.WriteLine($"PDF processed and saved to '{outputPath}'.");
    }
}
