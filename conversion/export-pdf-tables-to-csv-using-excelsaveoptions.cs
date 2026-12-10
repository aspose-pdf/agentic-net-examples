// Export PDF Tables to CSV Using ExcelSaveOptions
//
// Demonstrates loading a PDF with Aspose.Pdf, exporting its tables to a CSV file using the default
// ExcelSaveOptions, and saving the output.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "DefaultTables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Export tables using ExcelSaveOptions with default settings
            ExcelSaveOptions excelOpts = new ExcelSaveOptions(); // defaults
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Tables exported to CSV: {outputPath}");
    }
}