// Update PDF Title and Add Custom Metadata with PdfFileInfo
//
// Demonstrates how to load a PDF using PdfFileInfo, change the built‑in Title property, add a
// custom metadata entry, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileInfo resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "UpdatedTitleVersion.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – wrap in using for deterministic cleanup
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Modify the built‑in Title property
            pdfInfo.Title = "New Document Title";

            // Add a custom metadata entry named "Version"
            pdfInfo.SetMetaInfo("Version", "2.0");

            // Persist the changes to a new file
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}