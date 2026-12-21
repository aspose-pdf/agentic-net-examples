// Convert PDF to XLSX with Blank Column
//
// Demonstrates how to convert a PDF document to an XLSX workbook using Aspose.Pdf while inserting
// an empty column as the first column of the worksheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "data_sheet.pdf";
        const string outputPath = "data_sheet_blank.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure Excel save options: insert a blank column at the start and set format to XLSX
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    InsertBlankColumnAtFirst = true,
                    Format = ExcelSaveOptions.ExcelFormat.XLSX
                };

                // Save the PDF as an XLSX file using the specified options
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