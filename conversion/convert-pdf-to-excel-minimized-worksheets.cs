// Convert PDF to XLSX with Minimized Worksheets
//
// Shows how to convert a PDF document to an XLSX Excel file using Aspose.Pdf while enabling the
// MinimizeTheNumberOfWorksheets option.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "financials.pdf";
        const string outputPath = "financials_min.xlsx";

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
                ExcelSaveOptions options = new ExcelSaveOptions
                {
                    // Ensure the output format is XLSX
                    Format = ExcelSaveOptions.ExcelFormat.XLSX,
                    // Minimize the number of worksheets in the resulting workbook
                    MinimizeTheNumberOfWorksheets = true
                };

                // Save the PDF as an Excel workbook with the specified options
                doc.Save(outputPath, options);
            }

            Console.WriteLine($"Conversion completed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}