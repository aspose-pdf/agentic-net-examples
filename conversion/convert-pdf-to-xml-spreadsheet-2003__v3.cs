// Convert PDF to XML Spreadsheet 2003
//
// Demonstrates loading a PDF with Aspose.Pdf and saving it as an XML Spreadsheet 2003 file using
// ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "summary.pdf";
        const string outputPath = "summary.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce XML Spreadsheet 2003 format
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003
            };

            // Save the document as XML Spreadsheet 2003
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"PDF converted to XML Spreadsheet 2003: {outputPath}");
    }
}