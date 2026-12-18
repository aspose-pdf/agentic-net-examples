// Extract Embedded Attachments from PDF
//
// Demonstrates how to iterate the Document.EmbeddedFiles collection, retrieve each
// FileSpecification, and save the embedded attachment to a local folder.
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
        const string outputFolder = "ExtractedAttachments";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Document.EmbeddedFiles is a collection of FileSpecification objects
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                // Build a safe file name (avoid path traversal)
                string safeFileName = Path.GetFileName(fileSpec.Name ?? "attachment.bin");
                string outputPath = Path.Combine(outputFolder, safeFileName);

                // Save the embedded file to disk using the Contents stream
                using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                using (Stream content = fileSpec.Contents)
                {
                    content.CopyTo(outStream);
                }

                Console.WriteLine($"Extracted: {safeFileName} -> {outputPath}");
            }
        }

        Console.WriteLine("All attachments have been extracted.");
    }
}
