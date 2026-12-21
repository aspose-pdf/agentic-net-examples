// Convert PDF to XML Spreadsheet 2003 with Blank Column
//
// Demonstrates how to convert a PDF document to an XML Spreadsheet 2003 file using Aspose.Pdf while
// enabling InsertBlankColumnAtFirst to add an empty column at the start of each sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions are in this namespace
using Aspose.Pdf;               // ExcelSaveOptions resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "data_sheet.pdf";
        const string outputPath = "data_sheet_blank.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions for XML Spreadsheet 2003 output
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Set the target format to XML Spreadsheet 2003
                Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003,
                // Insert a blank column at the beginning of each sheet
                InsertBlankColumnAtFirst = true
            };

            // Save the PDF as an XML Spreadsheet using the configured options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}