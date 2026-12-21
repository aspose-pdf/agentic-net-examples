// Convert PDF to ODS with Blank First Column
//
// Shows how to convert a PDF document to an ODS spreadsheet using Aspose.Pdf while inserting a
// blank column at the beginning of the sheet.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice.pdf";
        const string outputPath = "invoice_blank.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure ExcelSaveOptions for ODS output with a blank column at the start
                ExcelSaveOptions saveOptions = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.ODS,
                    InsertBlankColumnAtFirst = true
                };

                // Save the PDF as ODS using the specified options
                doc.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Conversion successful: '{outputPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}