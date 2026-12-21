// Convert PDF to CSV using ExcelSaveOptions
//
// Demonstrates how to load a PDF document with Aspose.Pdf and save it as a CSV file by configuring
// ExcelSaveOptions to use the CSV format.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "financials.pdf";
        const string outputPath = "financials.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to output CSV format
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.CSV
            };

            // Save the document as CSV using the explicit SaveOptions
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"PDF converted to CSV: {outputPath}");
    }
}