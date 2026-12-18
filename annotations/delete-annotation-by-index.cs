// Delete Annotation by Index on a PDF Page
//
// Shows how to remove a specific annotation from a given page of a PDF using Aspose.Pdf and then
// save the updated document.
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
        const string outputPath = "output.pdf";
        const int    pageNumber = 2;   // page to modify (1‑based)
        const int    annotationIndex = 1; // index of annotation to delete (1‑based)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the requested page exists
            if (pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist. Total pages: {doc.Pages.Count}");
                return;
            }

            // Get the target page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[pageNumber];

            // Verify the annotation index is within range
            if (annotationIndex < 1 || annotationIndex > page.Annotations.Count)
            {
                Console.Error.WriteLine($"Annotation index {annotationIndex} is out of range. Annotations on page {pageNumber}: {page.Annotations.Count}");
                return;
            }

            // Delete the annotation by its 1‑based index
            page.Annotations.Delete(annotationIndex);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotation #{annotationIndex} on page {pageNumber} deleted. Saved to '{outputPath}'.");
    }
}