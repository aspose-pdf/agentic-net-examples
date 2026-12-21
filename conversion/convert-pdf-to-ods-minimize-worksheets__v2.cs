// Convert PDF to ODS with Minimized Worksheets
//
// Demonstrates converting a PDF file to an ODS spreadsheet using Aspose.Pdf, setting the output
// format to ODS and enabling MinimizeTheNumberOfWorksheets to reduce the number of generated
// worksheets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, ExcelSaveOptions, etc.

class Program
{
    static void Main()
    {
        const string inputPath  = "data_sheet.pdf";
        const string outputPath = "data_sheet_min.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce ODS and minimize worksheets.
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Specify ODS output format.
                Format = ExcelSaveOptions.ExcelFormat.ODS,
                // Reduce the number of worksheets when possible.
                MinimizeTheNumberOfWorksheets = true
            };

            // Save the document as ODS using the configured options.
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}