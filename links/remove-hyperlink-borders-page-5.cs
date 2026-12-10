// Remove Hyperlink Borders on PDF Page 5
//
// Demonstrates loading a PDF with Aspose.Pdf, locating page 5, iterating its link annotations,
// setting the border width to zero to hide the hyperlink borders, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 5 exists (pages are 1‑based)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document has fewer than 5 pages.");
                return;
            }

            Page page5 = doc.Pages[5];

            // Remove border from hyperlink (LinkAnnotation) annotations
            foreach (Annotation annot in page5.Annotations)
            {
                if (annot is LinkAnnotation link)
                {
                    link.Border.Width = 0; // hide border
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}