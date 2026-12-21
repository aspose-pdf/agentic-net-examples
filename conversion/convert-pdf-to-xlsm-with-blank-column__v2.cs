// Convert PDF to XLSM with Blank Column
//
// Demonstrates how to convert a PDF file to an XLSM workbook using Aspose.Pdf, enabling the
// InsertBlankColumnAtFirst option and setting the output format to XLSM.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "report.pdf";
        const string outputPath = "report_blank.xlsm";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure Excel save options: insert a blank column at the first position
                // and set the output format to XLSM.
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    InsertBlankColumnAtFirst = true,
                    Format = ExcelSaveOptions.ExcelFormat.XLSM
                };

                // Save the PDF as an XLSM workbook using the specified options.
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Conversion successful: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}