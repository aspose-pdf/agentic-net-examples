// Increase Ink Annotation Border Width in PDF
//
// Shows how to load a PDF, find Ink annotations on page three, set their border width to 3 points,
// and save the modified document.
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
        const string outputPath = "InkWidthIncreased.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based; page 3 is accessed via Pages[3]
            Page page = doc.Pages[3];

            // Iterate over all annotations on the page and process only InkAnnotation objects
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is InkAnnotation inkAnnot)
                {
                    // Increase the border width to 3 points
                    inkAnnot.Border.Width = 3;
                }
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Ink annotation border widths increased and saved to '{outputPath}'.");
    }
}