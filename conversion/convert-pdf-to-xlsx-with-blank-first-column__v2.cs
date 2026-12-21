// Convert PDF to XLSX with a Blank First Column
//
// Demonstrates how to convert a PDF file to an XLSX workbook using Aspose.Pdf while inserting an
// empty column at the beginning of each sheet.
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
        const string outputPath = "summary_blank.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure Excel save options
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    // Ensure the output format is XLSX
                    Format = ExcelSaveOptions.ExcelFormat.XLSX,
                    // Insert a blank column at the beginning of each sheet
                    InsertBlankColumnAtFirst = true
                };

                // Save the PDF as an XLSX file using the specified options
                pdfDoc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}