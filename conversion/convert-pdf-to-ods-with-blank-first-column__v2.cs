// Convert PDF to ODS with Blank Column
//
// Demonstrates how to convert a PDF file to an ODS spreadsheet while inserting a blank column at
// the beginning using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "data_sheet.pdf";
        const string outputPath = "data_sheet_blank.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure ExcelSaveOptions for ODS output and insert a blank column at the start
                ExcelSaveOptions saveOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.ODS,
                    InsertBlankColumnAtFirst = true
                };

                // Save the PDF as ODS using the specified options
                doc.Save(outputPath, saveOpts);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}