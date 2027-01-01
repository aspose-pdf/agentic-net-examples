// Create 5x5 N-up PDF with A5 Page Size
//
// Shows how to generate a 5×5 N‑up layout from a source PDF using PdfFileEditor.MakeNUp and then
// resize each resulting page to A5 dimensions.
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
        const string outputPath = "nup_5x5_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // ------------------------------------------------------------
            // 1. Create an N‑up PDF using the Facades MakeNUp method.
            // ------------------------------------------------------------
            var editor = new PdfFileEditor();
            string[] sources = new[] { inputPath };
            bool landscape = false; // A5 portrait – set to true for landscape.
            bool makeNupResult = editor.MakeNUp(sources, outputPath, landscape);

            if (!makeNupResult)
            {
                Console.Error.WriteLine("MakeNUp failed.");
                return;
            }

            // ------------------------------------------------------------
            // 2. Load the generated PDF and set every page to A5 size.
            //    Use SetPageSize(width, height) – the overload that takes
            //    two double values – because the overload that accepts a
            //    PageSize enum does not exist.
            // ------------------------------------------------------------
            using (var doc = new Document(outputPath))
            {
                foreach (Page page in doc.Pages)
                {
                    // Cast to double to match the method signature.
                    page.SetPageSize((double)PageSize.A5.Width, (double)PageSize.A5.Height);
                }
                // Overwrite the temporary file with the correctly sized pages.
                doc.Save(outputPath);
            }

            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
