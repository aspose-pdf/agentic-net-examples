// Convert PDF to XLSM with Blank Column
//
// Demonstrates converting a PDF document to an XLSM workbook while inserting a blank column at the
// beginning of the sheet using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "specifications.pdf";
        const string outputPath = "specifications_blank.xlsm";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Configure Excel save options: XLSM format and insert a blank column at the start.
                ExcelSaveOptions saveOpts = new ExcelSaveOptions
                {
                    Format = ExcelSaveOptions.ExcelFormat.XLSM,
                    InsertBlankColumnAtFirst = true
                };

                // Save the PDF as an XLSM workbook using the specified options.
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