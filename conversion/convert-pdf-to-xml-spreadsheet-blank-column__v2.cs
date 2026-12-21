// Convert PDF to XML Spreadsheet with Blank Column
//
// Demonstrates converting a PDF file to XML Spreadsheet 2003 format using Aspose.Pdf while
// inserting a blank column at the first position of the worksheet.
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
        const string outputPath = "report_blank.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003,
                    InsertBlankColumnAtFirst = true
                };

                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Converted PDF to XML Spreadsheet: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}