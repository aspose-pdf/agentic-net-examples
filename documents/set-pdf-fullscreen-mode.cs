// Set PDF to Open in Full‑Screen Mode
//
// Shows how to load a PDF with Aspose.Pdf, set the document's PageMode to FullScreen, and save the
// updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "fullscreen.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the document to open in full-screen mode
            doc.PageMode = PageMode.FullScreen;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with full-screen mode to '{outputPath}'.");
    }
}