// Convert PDF to XML Spreadsheet 2003 with Blank Column
//
// Demonstrates how to convert a PDF document to the XML Spreadsheet 2003 format using Aspose.Pdf,
// inserting a blank column at the beginning of each sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace (contains Document and ExcelSaveOptions)

class Program
{
    static void Main()
    {
        const string inputPath  = "specifications.pdf";
        const string outputPath = "specifications_blank.xml";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure ExcelSaveOptions for XML Spreadsheet 2003 output
        ExcelSaveOptions excelOpts = new ExcelSaveOptions
        {
            // Specify the exact XML Spreadsheet 2003 format
            Format = ExcelSaveOptions.ExcelFormat.XMLSpreadSheet2003,
            // Insert a blank column at the beginning of each sheet
            InsertBlankColumnAtFirst = true
        };

        // Load the PDF and save it using the configured options
        using (Document doc = new Document(inputPath))
        {
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"PDF converted to XML Spreadsheet 2003 with blank column: {outputPath}");
    }
}