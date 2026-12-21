// Convert PDF to XLSM with Blank Column
//
// Demonstrates how to convert a PDF file to a macro‑enabled Excel workbook (XLSM) while inserting a
// blank column at the first position using Aspose.Pdf.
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
        const string outputPath = "invoice_blank.xlsm";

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
                // Configure Excel save options
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    // Enable insertion of a blank column at the first position
                    InsertBlankColumnAtFirst = true,
                    // Set the output format to XLSM (macro-enabled workbook)
                    Format = ExcelSaveOptions.ExcelFormat.XLSM
                };

                // Save the document as XLSM using the configured options
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"PDF successfully converted to XLSM: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}