// Convert PDF to XLSX with Aspose.Pdf
//
// Demonstrates how to load a PDF document and save it as an Excel XLSX workbook using Aspose.Pdf's
// ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace (contains Document, ExcelSaveOptions)

class Program
{
    static void Main()
    {
        const string inputPath  = "summary.pdf";
        const string outputPath = "summary.xlsx";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce an XLSX file
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Explicitly set the desired Excel format (XLSX)
                Format = ExcelSaveOptions.ExcelFormat.XLSX
            };

            // Save the PDF as an Excel workbook using the options above
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: '{outputPath}'");
    }
}