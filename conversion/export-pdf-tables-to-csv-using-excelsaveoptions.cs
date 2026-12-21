// Export PDF Tables to CSV with ExcelSaveOptions
//
// Demonstrates how to load a PDF document and export its tables to a CSV file using Aspose.Pdf's
// ExcelSaveOptions with default settings.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "DefaultTables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Export tables using ExcelSaveOptions with default settings.
                // Passing the SaveOptions ensures the output is written as a non‑PDF format.
                ExcelSaveOptions excelOpts = new ExcelSaveOptions();
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Tables exported to CSV: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}