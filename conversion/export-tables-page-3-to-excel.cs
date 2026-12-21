// Export Tables from Page 3 to Excel
//
// Shows how to extract the third page of a PDF and export any tables on that page to an Excel
// workbook using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class ExportPage3Tables
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputExcelPath = "Page3Tables.xlsx";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the original PDF document
        Document pdfDoc = new Document(inputPdfPath);

        // Verify that the PDF has at least three pages
        if (pdfDoc.Pages.Count < 3)
        {
            Console.Error.WriteLine("The PDF does not contain a third page.");
            return;
        }

        // Create a new document that contains only page 3 (pages are 1‑based)
        Document page3Doc = new Document();
        page3Doc.Pages.Add(pdfDoc.Pages[3]);

        // Configure Excel export options – the default format is XLSX, so no need to set Format
        ExcelSaveOptions excelOpts = new ExcelSaveOptions();

        // Save the single‑page document to Excel; tables on that page are exported automatically
        page3Doc.Save(outputExcelPath, excelOpts);

        Console.WriteLine($"Tables from page 3 have been exported to '{outputExcelPath}'.");
    }
}
