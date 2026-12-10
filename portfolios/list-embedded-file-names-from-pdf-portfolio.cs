// List Embedded File Names from PDF Portfolio
//
// Demonstrates how to open a PDF portfolio, enumerate its embedded files, and write each file's
// name to a text file.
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
        const string outputPath = "collection_names.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF portfolio inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Check if there are any embedded files
            if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
            {
                Console.WriteLine("No embedded files found in the PDF portfolio.");
                return;
            }

            // Write each embedded file's Name to the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Guard against null names
                    string name = fileSpec.Name ?? string.Empty;
                    writer.WriteLine(name);
                }
            }
        }

        Console.WriteLine($"Embedded file names have been saved to '{outputPath}'.");
    }
}