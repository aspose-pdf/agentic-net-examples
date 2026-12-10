// Extract Link Annotation Rectangles from PDF Page 12
//
// Shows how to load a PDF, retrieve all link annotations on page 12, and write their rectangle
// coordinates to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "rectangles_page12.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document does not contain page 12.");
                return;
            }

            // Retrieve all link annotations on page 12 using LINQ filtering (no AnnotationSelector needed)
            var linkAnnotations = doc.Pages[12].Annotations
                                         .OfType<LinkAnnotation>();

            // Write the rectangle coordinates of each link annotation to a text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath))
            {
                foreach (LinkAnnotation link in linkAnnotations)
                {
                    // Use fully qualified type name for Rectangle to avoid ambiguity
                    Aspose.Pdf.Rectangle rect = link.Rect;

                    // Write rectangle coordinates in the format: llx,lly,urx,ury
                    writer.WriteLine($"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                }
            }

            Console.WriteLine($"Link rectangles from page 12 saved to '{outputTxtPath}'.");
        }
    }
}
