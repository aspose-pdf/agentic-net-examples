// Convert PDF to XLSX with Minimized Worksheets
//
// Demonstrates how to convert a PDF file to an XLSX workbook using Aspose.Pdf while enabling the
// MinimizeTheNumberOfWorksheets option to reduce the number of generated worksheets.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "summary.pdf";
        const string outputPath = "summary_min.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure Excel save options
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    // Ensure the output format is XLSX
                    Format = ExcelSaveOptions.ExcelFormat.XLSX,
                    // Minimize the number of worksheets in the resulting workbook
                    MinimizeTheNumberOfWorksheets = true
                };

                // Save the PDF as an Excel workbook using the specified options
                pdfDoc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Conversion successful: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}