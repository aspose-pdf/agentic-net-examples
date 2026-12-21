// Convert PDF to XLSX with Minimized Worksheets
//
// Demonstrates converting a PDF document to an XLSX spreadsheet using Aspose.Pdf while enabling the
// MinimizeTheNumberOfWorksheets option to reduce the number of generated worksheets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "specifications.pdf";
        const string outputPath = "specifications_min.xlsx";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and convert it to XLSX with minimized worksheets
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure Excel save options
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Ensure the output format is XLSX
                Format = ExcelSaveOptions.ExcelFormat.XLSX,
                // Combine tables into as few worksheets as possible
                MinimizeTheNumberOfWorksheets = true
            };

            // Save the document using the explicit options (required for non‑PDF formats)
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}