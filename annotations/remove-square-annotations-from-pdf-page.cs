// Remove Square Annotations from a PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, find all SquareAnnotation objects on page 4, delete
// them, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "SquaresRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least four pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Page indexing in Aspose.Pdf is 1‑based
            Page pageFour = doc.Pages[4];

            // Collect all SquareAnnotation instances on page four
            List<SquareAnnotation> squares = new List<SquareAnnotation>();
            foreach (Annotation annot in pageFour.Annotations)
            {
                if (annot is SquareAnnotation square)
                {
                    squares.Add(square);
                }
            }

            // Remove each collected SquareAnnotation from the page's annotation collection
            foreach (SquareAnnotation square in squares)
            {
                pageFour.Annotations.Remove(square);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"All SquareAnnotations removed from page 4. Saved as '{outputPath}'.");
    }
}