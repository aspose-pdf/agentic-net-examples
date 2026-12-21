// Convert PDF to XLSX with Minimized Worksheets
//
// Demonstrates how to convert a PDF file to an XLSX workbook using Aspose.Pdf while minimizing the
// number of generated worksheets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses, including ExcelSaveOptions, are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "data_sheet.pdf";
        const string outputPath = "data_sheet_min.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions for XLSX output
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Ensure the output format is XLSX
                Format = ExcelSaveOptions.ExcelFormat.XLSX,
                // Minimize the number of worksheets in the resulting workbook
                MinimizeTheNumberOfWorksheets = true
            };

            // Save the PDF as an Excel workbook using the explicit options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}