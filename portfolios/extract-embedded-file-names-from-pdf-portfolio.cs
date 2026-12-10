// Extract Embedded File Names from PDF Portfolio
//
// Loads a PDF portfolio, enumerates its embedded files, and writes each file name to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "portfolio.pdf";
        const string outputPath = "names.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF Portfolio inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Check if the document contains any embedded files
                if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
                {
                    Console.WriteLine("No embedded files found in the PDF portfolio.");
                    return;
                }

                // Collect the names of all embedded files using FileSpecification
                List<string> fileNames = new List<string>();
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    fileNames.Add(fileSpec.Name);
                }

                // Write the collected file names to a text file
                File.WriteAllLines(outputPath, fileNames);
                Console.WriteLine($"Embedded file names have been written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
