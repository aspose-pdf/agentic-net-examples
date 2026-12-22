// Export PDF Pages to Excel Worksheets
//
// Demonstrates how to load a PDF file with Aspose.Pdf, convert each page into a separate worksheet,
// and save the result as an Excel workbook.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "tables.xlsx";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
            {
                // Save the PDF as an Excel workbook. Each PDF page is exported to a separate worksheet.
                Aspose.Pdf.ExcelSaveOptions excelOptions = new Aspose.Pdf.ExcelSaveOptions();
                doc.Save(outputPath, excelOptions);
            }

            Console.WriteLine($"Excel file created: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}