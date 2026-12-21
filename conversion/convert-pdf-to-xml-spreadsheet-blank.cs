// Convert PDF to XML Spreadsheet 2003 with Leading Blank Column
//
// Demonstrates how to convert a PDF file to the XML Spreadsheet 2003 format using Aspose.Pdf while
// inserting a blank column at the beginning of the sheet.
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
        const string outputPath = "summary_blank.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure ExcelSaveOptions for XML Spreadsheet 2003 with a leading blank column
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003,
                    InsertBlankColumnAtFirst = true
                };

                // Save the PDF as XML Spreadsheet using the specified options
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}