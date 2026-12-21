// Convert PDF to ODS with Blank Column Insertion
//
// Demonstrates converting a PDF document to an ODS spreadsheet using Aspose.Pdf while inserting a
// blank column as the first column and setting the output format to ODS.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // All SaveOptions subclasses are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "specifications.pdf";
        const string outputPath = "specifications_blank.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce ODS and insert a blank column at the start of each sheet
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Set the output format to ODS
                Format = ExcelSaveOptions.ExcelFormat.ODS,
                // Enable insertion of a blank column as the first column
                InsertBlankColumnAtFirst = true
            };

            // Save the document as ODS using the configured options
            doc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}