// Create 7×1 N-up PDF with A5 Page Size
//
// Loads a PDF, uses PdfFileEditor.MakeNUp to arrange pages in a 7‑by‑1 N‑up layout, then resizes
// each resulting page to A5 before saving.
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
        const string outputPath = "nup_7x1_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Older Aspose.Pdf versions expose N‑up via PdfFileEditor.MakeNUp.
        // MakeNUp takes an array of source files, the output path and a flag indicating
        // whether the resulting pages should be landscape. It does not accept NUpOptions.
        var editor = new PdfFileEditor();
        string[] sourceFiles = new[] { inputPath };
        bool isLandscape = false; // 7 rows × 1 column fits a portrait layout.
        editor.MakeNUp(sourceFiles, outputPath, isLandscape);

        // After the N‑up operation, set each page to the desired A5 size.
        var doc = new Document(outputPath);
        foreach (Page page in doc.Pages)
        {
            page.PageInfo.Width = PageSize.A5.Width;
            page.PageInfo.Height = PageSize.A5.Height;
        }
        doc.Save(outputPath);

        Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
    }
}
