// Convert PDF to XML Spreadsheet 2003 with Blank Column
//
// Loads a PDF document and saves it as an XML Spreadsheet 2003 file using Aspose.Pdf, with the
// InsertBlankColumnAtFirst option enabled to add an empty column at the beginning of each sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "invoice.pdf";
        const string outputPath = "invoice_blank.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce XML Spreadsheet 2003
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Insert a blank column at the beginning of each sheet
                InsertBlankColumnAtFirst = true,
                // Specify the exact XML Spreadsheet 2003 format
                Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003
            };

            // Save the PDF as an XML Spreadsheet using the configured options
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}