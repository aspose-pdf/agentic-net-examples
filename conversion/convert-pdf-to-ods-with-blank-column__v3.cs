// Convert PDF to ODS with InsertBlankColumnAtFirst
//
// Demonstrates how to convert a PDF document to an ODS spreadsheet using Aspose.Pdf while inserting
// a blank column at the beginning of the sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "catalog.pdf";
        const string outputPath = "catalog_blank.ods";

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

            // Save the document as ODS using the configured options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}