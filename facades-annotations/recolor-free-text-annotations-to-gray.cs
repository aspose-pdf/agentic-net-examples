// Recolor Free Text Annotations to Gray
//
// Loads a PDF, iterates through each page, finds all Free Text annotations and changes their color
// to gray, then saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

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

        // Load the PDF with the high‑level Document API (facade classes like PdfContentEditor do not expose annotation helpers).
        Document doc = new Document(inputPath);

        // Iterate through all pages (Aspose.Pdf uses 1‑based indexing).
        for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
        {
            Page page = doc.Pages[pageNum];

            // Iterate over the annotations collection. Modifying the collection while iterating is safe because we only change properties.
            foreach (Annotation annot in page.Annotations)
            {
                // Process only Free Text annotations.
                if (annot.AnnotationType == AnnotationType.FreeText)
                {
                    // Change the annotation's color to gray.
                    annot.Color = Color.Gray;
                }
            }
        }

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"Free Text annotations recolored and saved to '{outputPath}'.");
    }
}
