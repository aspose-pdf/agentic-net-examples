// Convert PDF to ODS with Minimized Worksheets
//
// Shows how to convert a PDF document to an ODS spreadsheet while minimizing the number of
// worksheets using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce ODS and minimize worksheets
            ExcelSaveOptions saveOptions = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.ODS,
                MinimizeTheNumberOfWorksheets = true
            };

            // Save the document as ODS using the configured options
            doc.Save(outputPath, saveOptions);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}