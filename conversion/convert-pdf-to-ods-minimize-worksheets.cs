// Convert PDF to ODS with Minimized Worksheets
//
// Shows how to convert a PDF file to an ODS spreadsheet using Aspose.Pdf while enabling
// MinimizeTheNumberOfWorksheets to reduce the number of generated worksheets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "summary.pdf";
        const string outputPath = "summary_min.ods";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Configure ExcelSaveOptions for ODS output
                ExcelSaveOptions saveOpts = new ExcelSaveOptions
                {
                    // Set the target format to ODS
                    Format = ExcelSaveOptions.ExcelFormat.ODS,
                    // Minimize the number of worksheets in the resulting file
                    MinimizeTheNumberOfWorksheets = true
                };

                // Save the document as ODS using the explicit options
                doc.Save(outputPath, saveOpts);
            }

            Console.WriteLine($"Conversion successful: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}