// Create 2×6 N-up PDF with A5 Page Size
//
// Shows how to generate a 2×6 N‑up layout from an existing PDF and resize each resulting page to A5
// using Aspose.Pdf.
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
        const string outputPath = "nup_2x6_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var editor = new PdfFileEditor();
        // Create a 2×6 N‑up layout (portrait = false). The method returns true on success.
        bool success = editor.MakeNUp(new[] { inputPath }, outputPath, false);
        if (!success)
        {
            Console.Error.WriteLine("Failed to create N‑up PDF.");
            return;
        }

        // Adjust each page to A5 size.
        var resultDoc = new Document(outputPath);
        foreach (Page page in resultDoc.Pages)
        {
            // Preferred way: set the size via PageInfo properties.
            page.PageInfo.Width = PageSize.A5.Width;
            page.PageInfo.Height = PageSize.A5.Height;
        }
        resultDoc.Save(outputPath);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
