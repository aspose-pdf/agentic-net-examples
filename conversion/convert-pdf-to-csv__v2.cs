// Convert PDF to CSV using ExcelSaveOptions
//
// Demonstrates how to load a PDF document with Aspose.Pdf and save it as a CSV file by configuring
// ExcelSaveOptions to use the CSV format.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "report.pdf";
        const string outputPath = "report.csv";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce CSV output
            ExcelSaveOptions saveOptions = new ExcelSaveOptions
            {
                // Explicitly set the format to CSV
                Format = ExcelSaveOptions.ExcelFormat.CSV
            };

            // Save the document as CSV using the options
            doc.Save(outputPath, saveOptions);
        }

        Console.WriteLine($"PDF converted to CSV and saved as '{outputPath}'.");
    }
}