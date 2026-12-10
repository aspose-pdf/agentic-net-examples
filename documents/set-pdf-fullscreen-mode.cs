// Set PDF to Open in Full‑Screen Mode
//
// Demonstrates loading a PDF with Aspose.Pdf, setting the document's PageMode to FullScreen, and
// saving the modified file.
//
// Aspose.PDF for .NET 26.11.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "fullscreen.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the document to open in full‑screen mode
            doc.PageMode = PageMode.FullScreen;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with full‑screen mode to '{outputPath}'.");
    }
}