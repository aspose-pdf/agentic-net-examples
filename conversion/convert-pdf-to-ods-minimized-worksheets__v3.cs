// Convert PDF to ODS with Minimized Worksheets
//
// Shows how to convert a PDF document to an ODS spreadsheet using Aspose.Pdf while enabling the
// MinimizeTheNumberOfWorksheets option.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "catalog.pdf";
        const string outputPath = "catalog_min.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Configure Excel save options for ODS output
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Minimize the number of worksheets in the resulting ODS file
                MinimizeTheNumberOfWorksheets = true,
                // Specify ODS format explicitly
                Format = ExcelSaveOptions.ExcelFormat.ODS
            };

            // Save the PDF as ODS using the configured options
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}