// Create 3×2 N-up PDF using PdfFileEditor
//
// Shows how to load a PDF and use Aspose.Pdf.Facades.PdfFileEditor to generate a 3‑by‑2 N‑up
// layout, saving the result as a new PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string inputPdf  = "documentA.pdf";
        const string outputPdf = "nup_3x2.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdf}");
            return;
        }

        // Prepare the source files array for MakeNUp
        string[] sourceFiles = new string[] { inputPdf };

        // Landscape flag – false creates a portrait‑oriented N‑up layout,
        // true would rotate the pages to landscape.
        bool isLandscape = false;

        // Create the PdfFileEditor instance (it does NOT implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();

        // Perform the N‑up operation (3×2 layout is the default for MakeNUp)
        bool success = editor.MakeNUp(sourceFiles, outputPdf, isLandscape);

        // Report the result
        if (success)
            Console.WriteLine($"N‑up PDF created successfully: {outputPdf}");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}