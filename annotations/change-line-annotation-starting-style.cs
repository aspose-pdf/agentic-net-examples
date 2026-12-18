// Set Starting Style of Line Annotations to Square
//
// Loads a PDF, accesses page 8, iterates over its annotations, changes the starting line style of
// any LineAnnotation to a square, and saves the modified document.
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
        const string outputPath = "LinesStyleChanged.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int targetPageNumber = 8;
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];

            // Iterate over all annotations on the page and modify LineAnnotations
            foreach (Annotation annotation in page.Annotations)
            {
                if (annotation is LineAnnotation lineAnno)
                {
                    // Set the starting line style to Square
                    lineAnno.StartingStyle = LineEnding.Square;
                }
            }

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
