// Add Keywords Metadata to PDF
//
// Shows how to load a PDF with PdfFileInfo, set the Keywords metadata, and save the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "KeywordsAdded.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable – wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Set the Keywords metadata
                pdfInfo.Keywords = "Finance,2023";

                // Save the updated PDF to a new file
                pdfInfo.Save(outputPath);
            }

            Console.WriteLine($"Keywords added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}