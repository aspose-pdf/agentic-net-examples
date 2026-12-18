// Add File Attachment to PDF and Verify Count
//
// Demonstrates opening an existing PDF, attaching a file using FileSpecification, saving the
// document, and confirming the embedded file count.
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
        const string attachmentPath = "attachment.txt";

        // Verify required files exist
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
            // Create a FileSpecification for the attachment and add it to the PDF
            var fileSpec = new FileSpecification(attachmentPath, Path.GetFileName(attachmentPath))
            {
                // Explicitly set the file data (optional – the constructor already reads the file)
                Contents = new MemoryStream(File.ReadAllBytes(attachmentPath))
            };
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Enumerate embedded files and verify the count
            int attachmentCount = doc.EmbeddedFiles.Count;
            Console.WriteLine($"Embedded file count: {attachmentCount}");
            Console.WriteLine(attachmentCount == 1 ? "Attachment count verification succeeded." : "Attachment count verification failed.");
        }
    }
}
