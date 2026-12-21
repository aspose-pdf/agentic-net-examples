// Export PDF Tables to XLSX using ExcelSaveOptions
//
// Shows how to load a PDF, configure ExcelSaveOptions with the XLSX format, and save the document
// so that any tables are exported to an XLSX file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // All SaveOptions classes are in this namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";          // PDF containing tables
        const string outputPath = "TableExport.xlsx";   // Desired XLSX file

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
                // Configure ExcelSaveOptions to produce an XLSX file
                ExcelSaveOptions excelOpts = new ExcelSaveOptions
                {
                    // Explicitly set the format; otherwise the extension is ignored
                    Format = ExcelSaveOptions.ExcelFormat.XLSX
                };

                // Save the document (tables are exported automatically) as XLSX
                doc.Save(outputPath, excelOpts);
            }

            Console.WriteLine($"Tables exported successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}