// Convert PDF to CSV using Aspose.Pdf
//
// Shows how to load a PDF document and export its content as a CSV file by configuring
// ExcelSaveOptions with the CSV format.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "data_sheet.pdf";
        const string outputPath = "data_sheet.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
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

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}