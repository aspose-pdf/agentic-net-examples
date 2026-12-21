// Convert PDF to XLSM (Macro‑Enabled Excel)
//
// Demonstrates loading a PDF document with Aspose.Pdf and saving it as a macro‑enabled Excel
// workbook (XLSM) using ExcelSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "report.pdf";
        const string outputPath = "report.xlsm";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document pdfDoc = new Document(inputPath))
            {
                // Configure Excel save options for XLSM format
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.XLSM
                };

                // Save as XLSM
                pdfDoc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"PDF successfully converted to XLSM: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Conversion failed: {ex.Message}");
        }
    }
}