// Convert PDF to ODS with Minimized Worksheets
//
// Demonstrates how to convert a PDF file to an ODS spreadsheet while enabling the
// MinimizeTheNumberOfWorksheets option using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions classes are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "financials.pdf";
        const string outputPath = "financials_min.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce ODS and minimize worksheets
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.ODS,
                MinimizeTheNumberOfWorksheets = true
            };

            // Save the document as ODS using the explicit options (required for non‑PDF formats)
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}