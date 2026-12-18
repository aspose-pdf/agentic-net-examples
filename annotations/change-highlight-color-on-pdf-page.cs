// Change Highlight Annotation Color on PDF Page
//
// Loads a PDF, finds all highlight annotations on page 2, changes their color to orange, and saves
// the result as a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "HighlightsModified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 2 is accessed with index 2
            Page pageTwo = doc.Pages[2];

            // Iterate over all annotations on page 2
            foreach (Annotation annot in pageTwo.Annotations)
            {
                // Process only HighlightAnnotation instances
                if (annot is HighlightAnnotation highlight)
                {
                    // Set the highlight color to orange using Aspose.Pdf.Color (cross‑platform)
                    highlight.Color = Aspose.Pdf.Color.FromRgb(1.0, 0.5, 0.0); // orange
                }
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}