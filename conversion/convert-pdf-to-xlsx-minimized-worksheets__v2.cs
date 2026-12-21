// Convert PDF to XLSX with Minimized Worksheets
//
// Demonstrates how to convert a PDF file to an XLSX workbook using Aspose.Pdf while enabling
// MinimizeTheNumberOfWorksheets to reduce the number of generated worksheets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "report.pdf";
        const string outputPath = "report_min.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure Excel save options
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    // Ensure XLSX format
                    Format = ExcelSaveOptions.ExcelFormat.XLSX,
                    // Minimize the number of worksheets in the output
                    MinimizeTheNumberOfWorksheets = true
                };

                // Save the PDF as an Excel workbook
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"PDF successfully converted to XLSX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}