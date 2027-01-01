// Update PDF Title Metadata using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Title metadata, and persisting the
// changes to a new file.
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
        const string outputPath = "TitleUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Assign a new title to the PDF document.
            pdfInfo.Title = "Annual Report";

            // Persist the changes to a new file.
            pdfInfo.SaveNewInfo(outputPath);
        }

        Console.WriteLine($"Title updated and saved to '{outputPath}'.");
    }
}