// Remove Specific Caret Annotation from PDF
//
// Demonstrates loading a PDF, locating a CaretAnnotation with a given title on a specific page,
// removing it, and saving the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document has fewer than 2 pages.");
                return;
            }

            Page page = doc.Pages[2];

            // Locate the CaretAnnotation titled "Obsolete"
            Annotation toRemove = null;
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is CaretAnnotation caret && caret.Title == "Obsolete")
                {
                    toRemove = caret;
                    break;
                }
            }

            // Remove the annotation if it was found
            if (toRemove != null)
            {
                page.Annotations.Remove(toRemove);
                Console.WriteLine("Obsolete caret annotation removed.");
            }
            else
            {
                Console.WriteLine("No matching caret annotation found on page 2.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}