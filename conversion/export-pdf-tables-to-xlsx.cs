// Export PDF Tables to XLSX Workbook
//
// Shows how to configure ExcelSaveOptions to export tables from a PDF document into an XLSX
// workbook using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXlsx = "tables.xlsx";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Configure ExcelSaveOptions to export as XLSX
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Explicitly set the output format to XLSX
                Format = ExcelSaveOptions.ExcelFormat.XLSX
            };

            // Save the PDF (including tables) to an XLSX workbook
            pdfDoc.Save(outputXlsx, excelOpts);
        }

        Console.WriteLine($"PDF tables exported to XLSX workbook: {outputXlsx}");
    }
}