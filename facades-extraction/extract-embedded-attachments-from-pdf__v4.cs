// Extract PDF Attachments and Save to Folder
//
// Demonstrates how to load a PDF with Aspose.Pdf, enumerate its embedded files, and write each
// attachment to an output directory.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "Output/Attachments";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPdf))
            {
                // The EmbeddedFiles collection holds all attached files (PDF portfolio)
                if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
                {
                    Console.WriteLine("No attachments found in the PDF.");
                    return;
                }

                int i = 1;
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Use the original name if present; otherwise generate a fallback name
                    string attachmentName = !string.IsNullOrEmpty(fileSpec.Name)
                        ? fileSpec.Name
                        : $"attachment_{i}";

                    string outputPath = Path.Combine(outputDir, attachmentName);

                    // Ensure the stream is positioned at the beginning before copying
                    if (fileSpec.Contents.CanSeek)
                        fileSpec.Contents.Position = 0;

                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        fileSpec.Contents.CopyTo(outStream);
                    }

                    Console.WriteLine($"Saved attachment {i}/{doc.EmbeddedFiles.Count}: {outputPath}");
                    i++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
