// Add Custom Metadata to PDF using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, adding custom metadata entries, and saving the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "UpdatedCustom.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF using PdfFileInfo (facade API)
            using (PdfFileInfo info = new PdfFileInfo(inputPath))
            {
                // Add custom metadata entries
                info.SetMetaInfo("Dept", "HR");
                info.SetMetaInfo("Confidential", "Yes");

                // Save the PDF with updated metadata
                info.Save(outputPath);
            }

            Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}