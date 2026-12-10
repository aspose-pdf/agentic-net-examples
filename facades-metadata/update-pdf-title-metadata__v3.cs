// Update PDF Title Metadata using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Title metadata, and saving the updated
// document to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "TitleUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block.
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Assign the new title.
                pdfInfo.Title = "Annual Report";

                // Persist the changes to a new PDF file.
                pdfInfo.SaveNewInfo(outputPath);
            }

            Console.WriteLine($"Title updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}