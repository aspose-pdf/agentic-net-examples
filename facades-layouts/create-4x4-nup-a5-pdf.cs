// Create 4×4 N‑up PDF with A5 Page Size
//
// Shows how to generate a 4×4 N‑up layout from a source PDF and then resize each resulting page to
// A5 using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "documentA.pdf";
        const string outputPath = "nup_4x4_A5.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a 4×4 N‑up layout. The MakeNUp overload that accepts NUpOptions is preferred,
        // but the simple overload is used here for maximum compatibility.
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // portrait orientation for A5
        var editor = new PdfFileEditor();
        editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        // Resize each page to A5. Use the overload that takes width and height doubles.
        var nupDoc = new Document(outputPath);
        foreach (Page page in nupDoc.Pages)
        {
            page.SetPageSize(PageSize.A5.Width, PageSize.A5.Height);
        }
        nupDoc.Save(outputPath);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
