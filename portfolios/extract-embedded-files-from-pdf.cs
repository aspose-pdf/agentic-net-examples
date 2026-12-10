// Extract Embedded Files from PDF
//
// Shows how to load a PDF with Aspose.Pdf, enumerate its embedded files collection, and write each
// file to disk using the original file name extracted via Path.GetFileName.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "ExtractedFiles";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Access the collection of embedded files
                var embeddedFiles = doc.EmbeddedFiles;

                if (embeddedFiles == null || embeddedFiles.Count == 0)
                {
                    Console.WriteLine("No embedded files found in the PDF.");
                    return;
                }

                // Iterate over each embedded file specification
                foreach (FileSpecification fileSpec in embeddedFiles)
                {
                    // Use the original name, then extract only the file name part
                    string originalName = fileSpec.Name ?? "Unnamed";
                    string fileName = Path.GetFileName(originalName);

                    // Fallback in case the name is empty or invalid
                    if (string.IsNullOrWhiteSpace(fileName))
                        fileName = Guid.NewGuid().ToString();

                    string outputPath = Path.Combine(outputDir, fileName);

                    // Write the embedded file's content stream to disk
                    using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        // Ensure the stream is positioned at the beginning
                        if (fileSpec.Contents.CanSeek)
                            fileSpec.Contents.Position = 0;
                        fileSpec.Contents.CopyTo(outStream);
                    }

                    Console.WriteLine($"Extracted: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
