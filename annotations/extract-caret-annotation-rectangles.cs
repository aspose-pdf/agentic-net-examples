// Extract Caret Annotation Rectangles from a PDF Page
//
// Loads a PDF, accesses page 3, finds all caret annotations, and writes their rectangle coordinates
// to a text file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "caret_rectangles.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 3 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            Page page = doc.Pages[3];

            // Write rectangle data to a text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is CaretAnnotation caret)
                    {
                        // Use the correct property for annotation bounds
                        Aspose.Pdf.Rectangle rect = caret.Rect;
                        // Output format: llx,lly,urx,ury
                        writer.WriteLine($"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                    }
                }
            }
        }

        Console.WriteLine($"Caret annotation rectangles saved to '{outputPath}'.");
    }
}
