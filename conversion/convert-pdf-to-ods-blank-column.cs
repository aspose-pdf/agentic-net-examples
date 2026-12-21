// Convert PDF to ODS with Blank First Column
//
// Demonstrates how to convert a PDF document to an ODS spreadsheet using Aspose.Pdf, enabling the
// InsertBlankColumnAtFirst option to add an empty column at the beginning of each sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "report.pdf";
        const string outputPath = "report_blank.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce ODS and insert a blank column at the start
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Set the target format to ODS
                Format = ExcelSaveOptions.ExcelFormat.ODS,
                // Enable insertion of a blank column as the first column in each sheet
                InsertBlankColumnAtFirst = true
            };

            // Save the PDF as ODS using the configured options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}