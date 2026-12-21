// Convert PDF to ODS with Blank Column Insertion
//
// Demonstrates loading a PDF document and saving it as an ODS spreadsheet while inserting a blank
// column at the beginning of each sheet using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "financials.pdf";
        const string outputPath = "financials_blank.ods";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Configure Excel save options for ODS output
                ExcelSaveOptions saveOptions = new ExcelSaveOptions
                {
                    // Set the output format to ODS
                    Format = ExcelSaveOptions.ExcelFormat.ODS,
                    // Insert a blank column at the beginning of each sheet
                    InsertBlankColumnAtFirst = true
                };

                // Save the document as ODS using the specified options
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