// Set PDF Keywords and Custom Metadata using PdfFileInfo
//
// Demonstrates how to load a PDF with PdfFileInfo, assign standard Keywords, add a custom metadata
// entry, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "KeywordsCategory.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (Facades API)
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Set the standard Keywords property
                pdfInfo.Keywords = "Finance, Report";

                // Add custom metadata entry: Category = Finance
                pdfInfo.SetMetaInfo("Category", "Finance");

                // Save the PDF with updated metadata to a new file
                pdfInfo.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}