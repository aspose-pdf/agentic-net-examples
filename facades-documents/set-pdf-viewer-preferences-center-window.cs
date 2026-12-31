// Set PDF Viewer Preferences: No Page Mode and Center Window
//
// Shows how to modify a PDF's viewer settings by disabling any page mode UI and centering the
// viewer window using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core API for PDF manipulation

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "fullscreencenter.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF using the high‑level Document class (PdfContentEditor does not expose viewer settings)
        using (Document doc = new Document(inputPath))
        {
            // Set viewer preferences: no page mode UI and center the window on screen
            doc.PageMode = PageMode.UseNone;   // disables any page mode UI (e.g., bookmarks, thumbnails)
            doc.CenterWindow = true;           // centers the PDF viewer window when opened

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated viewer settings to '{outputPath}'.");
    }
}