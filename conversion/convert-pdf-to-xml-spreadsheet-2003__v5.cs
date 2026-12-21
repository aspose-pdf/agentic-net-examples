// Convert PDF to XML Spreadsheet 2003
//
// Demonstrates loading a PDF with Aspose.Pdf and saving it as an XML Spreadsheet 2003 file using
// ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "financials.pdf";
        const string outputPath = "financials.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Specify Excel save options with XML Spreadsheet 2003 format
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003
                };
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"PDF successfully converted to XML Spreadsheet: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}