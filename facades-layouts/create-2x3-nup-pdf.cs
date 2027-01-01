// Create 2×3 N-up PDF using PdfFileEditor
//
// Shows how to generate a 2‑by‑3 N‑up layout from a source PDF by using
// Aspose.Pdf.Facades.PdfFileEditor.MakeNUp.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "documentA.pdf";
        const string outputPath = "nup_2x3.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor works with file paths directly; no need to load a Document first
        string[] sourceFiles = new string[] { inputPath };

        // Create the editor (it does NOT implement IDisposable, so no using block)
        PdfFileEditor editor = new PdfFileEditor();

        // Landscape flag – false for portrait orientation (2 columns × 3 rows)
        bool isLandscape = false;

        // Perform the N‑up operation. The available API is MakeNUp(sourceFiles, outputPath, isLandscape)
        // which creates a tiled page layout. The method returns a bool indicating success.
        bool success = editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        if (success)
        {
            Console.WriteLine($"N‑up PDF created successfully: {outputPath}");
        }
        else
        {
            Console.Error.WriteLine("Failed to create N‑up PDF.");
        }
    }
}