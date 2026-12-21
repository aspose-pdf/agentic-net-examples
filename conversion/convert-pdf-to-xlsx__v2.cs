// Convert PDF to Excel (XLSX)
//
// Shows how to load a PDF document with Aspose.Pdf and save it as an XLSX workbook using
// ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, ExcelSaveOptions are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "report.pdf";
        const string outputPath = "report.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce XLSX format
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.XLSX
            };

            // Save the document as an Excel workbook; passing SaveOptions ensures non‑PDF output
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"PDF converted to Excel: {outputPath}");
    }
}