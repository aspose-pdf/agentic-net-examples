// Add File Attachment to PDF and Extract It
//
// Demonstrates loading a PDF, embedding a file as an attachment using FileSpecification, saving the
// PDF, and extracting the attachment back to disk.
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
        const string attachmentPath = "sample.txt";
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a FileSpecification for the attachment.
            // The first argument is a description (commonly the file name),
            // the second argument can be a file path or a stream.
            FileSpecification fileSpec = new FileSpecification(
                Path.GetFileName(attachmentPath),
                attachmentPath);

            // Add the attachment to the PDF's EmbeddedFiles collection
            doc.EmbeddedFiles.Add(fileSpec);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Retrieve the first attachment using the indexer
            FileSpecification retrieved = doc.EmbeddedFiles[0];

            // Write the retrieved attachment back to disk as a demonstration
            string extractedPath = "extracted_" + Path.GetFileName(retrieved.Name);
            using (Stream source = retrieved.Contents)
            using (FileStream dest = File.Create(extractedPath))
            {
                source.CopyTo(dest);
            }
            Console.WriteLine($"Attachment '{retrieved.Name}' extracted to '{extractedPath}'.");
        }
    }
}
