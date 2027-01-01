// Add Custom Metadata to PDF using PdfFileInfo
//
// Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, and save the
// updated document.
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
        const string outputPath = "CustomMetaAdded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileInfo provides access to PDF document information and metadata.
            using (PdfFileInfo info = new PdfFileInfo(inputPath))
            {
                // Add a custom metadata entry.
                info.SetMetaInfo("Project", "Alpha");

                // Save the PDF with the updated metadata.
                info.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with custom metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}