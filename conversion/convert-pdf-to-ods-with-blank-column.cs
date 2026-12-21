// Convert PDF to ODS with InsertBlankColumnAtFirst
//
// Demonstrates how to convert a PDF file to an ODS spreadsheet using Aspose.Pdf while inserting a
// blank column at the beginning of the sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "summary.pdf";
        const string outputPath = "summary_blank.ods";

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
                Format                 = ExcelSaveOptions.ExcelFormat.ODS,
                InsertBlankColumnAtFirst = true
            };

            // Save the document as ODS using the explicit save options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}