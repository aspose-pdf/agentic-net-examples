// Convert PDF to CSV using Aspose.Pdf
//
// Demonstrates how to load a PDF document with Aspose.Pdf and export its contents to a CSV file
// using ExcelSaveOptions with the CSV format.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice.pdf";
        const string outputPath = "invoice.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Set up ExcelSaveOptions to export as CSV
            ExcelSaveOptions saveOptions = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.CSV
            };

            // Save the PDF content as a CSV file
            doc.Save(outputPath, saveOptions);
        }

        Console.WriteLine($"PDF successfully converted to CSV: {outputPath}");
    }
}