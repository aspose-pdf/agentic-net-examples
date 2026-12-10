// Extract Embedded File Names from PDF Portfolio
//
// Demonstrates how to read attachment filenames from a PDF Portfolio using Aspose.Pdf and write
// them to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "portfolio.pdf";
        const string outputPath = "portfolio_files.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Wrap Document in a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Access the collection of embedded files (PDF Portfolio)
                var embeddedFiles = doc.EmbeddedFiles;

                // If there are no embedded files, create an empty output file
                if (embeddedFiles == null || embeddedFiles.Count == 0)
                {
                    File.WriteAllText(outputPath, string.Empty);
                    Console.WriteLine("No embedded files found.");
                }
                else
                {
                    // Aspose collections are 1‑based; allocate an array for the names
                    var fileNames = new string[embeddedFiles.Count];
                    for (int i = 1; i <= embeddedFiles.Count; i++)
                    {
                        // Each entry is a FileSpecification; Name holds the attachment filename
                        fileNames[i - 1] = embeddedFiles[i].Name;
                    }

                    // Write each filename on a separate line
                    File.WriteAllLines(outputPath, fileNames);
                    Console.WriteLine($"Saved {embeddedFiles.Count} file names to '{outputPath}'.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}