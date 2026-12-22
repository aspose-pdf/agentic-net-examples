// Merge Annotations from Multiple PDFs into a Brochure
//
// Shows how to bind a target PDF, import annotations from several source PDFs, and save the
// combined document using Aspose.Pdf.Facades.PdfAnnotationEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string brochurePath = "brochure.pdf";
        const string outputPath   = "CombinedBrochure.pdf";

        // List of PDFs that contain annotations to be merged into the brochure
        string[] annotationSources = { "ann1.pdf", "ann2.pdf", "ann3.pdf" };

        // Verify the main brochure PDF exists
        if (!File.Exists(brochurePath))
        {
            Console.Error.WriteLine($"Error: brochure file not found: {brochurePath}");
            return;
        }

        // Verify at least one source PDF exists
        bool anySourceExists = false;
        foreach (var src in annotationSources)
        {
            if (File.Exists(src))
            {
                anySourceExists = true;
                break;
            }
        }
        if (!anySourceExists)
        {
            Console.Error.WriteLine("Error: none of the annotation source PDFs were found.");
            return;
        }

        try
        {
            // PdfAnnotationEditor does not implement IDisposable, so no using block is needed
            PdfAnnotationEditor editor = new PdfAnnotationEditor();

            // Bind the target brochure PDF
            editor.BindPdf(brochurePath);

            // Import annotations from each source PDF
            foreach (string srcPdf in annotationSources)
            {
                if (!File.Exists(srcPdf))
                {
                    Console.Error.WriteLine($"Warning: source PDF not found, skipping: {srcPdf}");
                    continue;
                }

                // ImportAnnotations expects a string[]; pass a single‑element array
                editor.ImportAnnotations(new[] { srcPdf });
            }

            // Save the combined result
            editor.Save(outputPath);
            Console.WriteLine($"Combined brochure saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
