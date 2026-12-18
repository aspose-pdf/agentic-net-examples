// Set Default View Index for PDF3D Annotation
//
// Loads a PDF, finds a PDF3DAnnotation on page 14, sets its DefaultViewIndex to 2, and saves the
// updated document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int targetPageNumber = 14;
            if (targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Document has only {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[targetPageNumber];

            // Find the first PDF3DAnnotation on the page and set its DefaultViewIndex
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is PDF3DAnnotation pdf3DAnnot)
                {
                    // Set the default view index to 2 (zero‑based index as per API)
                    pdf3DAnnot.SetDefaultViewIndex(2);
                    break; // Assuming only one such annotation needs to be modified
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
