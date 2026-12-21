// Convert PDF to XLSX with Leading Blank Column
//
// Demonstrates converting a PDF document to an XLSX workbook using Aspose.Pdf while inserting an
// empty column at the beginning of each sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "catalog.pdf";
        const string outputPath = "catalog_blank.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure ExcelSaveOptions to produce XLSX with a leading blank column
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    // Ensure the output format is XLSX
                    Format = ExcelSaveOptions.ExcelFormat.XLSX,
                    // Insert an empty column at the beginning of each sheet
                    InsertBlankColumnAtFirst = true
                };

                // Save the document as XLSX using the explicit options (required for non‑PDF formats)
                pdfDoc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}