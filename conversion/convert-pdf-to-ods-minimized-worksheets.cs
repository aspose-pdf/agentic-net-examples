// Convert PDF to ODS with Minimized Worksheets
//
// Shows how to convert a PDF document to an ODS spreadsheet while minimizing the number of
// worksheets using Aspose.Pdf's ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // not required here but commonly needed for PDF operations

class Program
{
    static void Main()
    {
        const string inputPath  = "invoice.pdf";
        const string outputPath = "invoice_min.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions for ODS output
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Specify ODS format
                Format = ExcelSaveOptions.ExcelFormat.ODS,
                // Minimize the number of worksheets in the resulting ODS file
                MinimizeTheNumberOfWorksheets = true
            };

            // Save the PDF as ODS using the configured options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}