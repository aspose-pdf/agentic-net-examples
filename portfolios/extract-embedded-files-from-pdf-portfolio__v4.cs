// Extract Embedded Files from PDF Portfolio
//
// Demonstrates how to load a PDF portfolio using Aspose.Pdf, enumerate its embedded files, and save
// each file to a specified output folder.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "portfolio.pdf";
        const string outputFolder = "ExtractedFiles";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF portfolio and ensure proper disposal
            using (Document doc = new Document(inputPath))
            {
                // If there are no embedded files, inform the user
                if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
                {
                    Console.WriteLine("No embedded files found in the PDF portfolio.");
                    return;
                }

                // Iterate over each embedded file (FileSpecification) and save it to the output folder
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    string outputPath = Path.Combine(outputFolder, fileSpec.Name);
                    using (FileStream outStream = File.Create(outputPath))
                    using (Stream content = fileSpec.Contents)
                    {
                        content.CopyTo(outStream);
                    }
                    Console.WriteLine($"Extracted: {fileSpec.Name} -> {outputPath}");
                }
            }

            Console.WriteLine("All embedded files have been extracted.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error extracting embedded files: {ex.Message}");
        }
    }
}
