// Remove Rich Media Annotations from a PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, locate RichMediaAnnotation objects on a specific page,
// delete them, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int targetPageNumber = 6;

            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages; page {targetPageNumber} does not exist.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];

            // Collect all RichMediaAnnotation instances on the page
            List<RichMediaAnnotation> richMediaAnnotations = new List<RichMediaAnnotation>();
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is RichMediaAnnotation richMedia)
                {
                    richMediaAnnotations.Add(richMedia);
                }
            }

            // Remove the collected annotations from the page
            foreach (RichMediaAnnotation richMedia in richMediaAnnotations)
            {
                page.Annotations.Delete(richMedia);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"RichMediaAnnotations removed from page {6}. Saved to '{outputPath}'.");
    }
}