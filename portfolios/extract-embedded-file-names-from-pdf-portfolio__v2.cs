// Extract Embedded File Names from PDF Portfolio
//
// Loads a PDF portfolio, reads the Name property of each embedded file, and writes the list of file
// names to a text file.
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
        const string inputPdf = "portfolio.pdf";
        const string outputTxt = "default_names.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Load the PDF (portfolio) inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify that the document contains embedded files (portfolio)
            if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
            {
                Console.WriteLine("No embedded files found in the portfolio.");
                return;
            }

            // Collect the names of all embedded files
            List<string> names = new List<string>();
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                // FileSpecification.Name returns the original file name of the embedded file
                names.Add(fileSpec.Name);
            }

            // Write the collected names to default_names.txt (overwrites if it exists)
            File.WriteAllLines(outputTxt, names);
            Console.WriteLine($"Extracted {names.Count} file name(s) to '{outputTxt}'.");
        }
    }
}
