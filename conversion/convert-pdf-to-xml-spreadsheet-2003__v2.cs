// Convert PDF to XML Spreadsheet 2003
//
// Demonstrates how to load a PDF document with Aspose.Pdf and save it as an XML Spreadsheet 2003
// file using ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, ExcelSaveOptions, etc.

class Program
{
    static void Main()
    {
        const string inputPath  = "report.pdf";
        const string outputPath = "report.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce XML Spreadsheet 2003 format
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Explicitly set the desired Excel format
                Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003
            };

            // Save the document using the options; extension alone is ignored without options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: '{outputPath}'");
    }
}