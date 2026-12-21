// Convert PDF to Macro-Enabled Excel (XLSM)
//
// Demonstrates loading a PDF with Aspose.Pdf and saving it as a macro‑enabled Excel workbook (XLSM)
// using ExcelSaveOptions.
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
        const string outputPath = "financials.xlsm";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure ExcelSaveOptions to produce an XLSM workbook
            ExcelSaveOptions excelOpts = new ExcelSaveOptions
            {
                // Explicitly set the format to XLSM (macro-enabled workbook)
                Format = ExcelSaveOptions.ExcelFormat.XLSM
            };

            // Save the PDF as an XLSM file using the specified options
            pdfDoc.Save(outputPath, excelOpts);
        }

        Console.WriteLine($"Conversion completed: {outputPath}");
    }
}