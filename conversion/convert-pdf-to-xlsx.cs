// Convert PDF to XLSX with Aspose.Pdf
//
// Demonstrates loading a PDF document and saving it as an XLSX file using Aspose.Pdf's
// ExcelSaveOptions. The example checks for the input file, configures the XLSX format, and performs
// the conversion.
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
        const string outputPath = "invoice.xlsx";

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
                // Configure Excel save options for XLSX format
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.XLSX
                };

                // Save the document as an XLSX file
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"PDF successfully converted to XLSX: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}