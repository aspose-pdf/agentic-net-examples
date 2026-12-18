// Set Link Annotation Border Width on Page 5
//
// Loads a PDF, finds the first LinkAnnotation on page 5, sets its border width to two points, and
// saves the modified document.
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (pages are 1‑based)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document contains fewer than 5 pages.");
                return;
            }

            Page page5 = doc.Pages[5];

            // Locate the first LinkAnnotation on page 5
            LinkAnnotation link = null;
            foreach (Annotation annot in page5.Annotations)
            {
                if (annot is LinkAnnotation la)
                {
                    link = la;
                    break;
                }
            }

            if (link == null)
            {
                Console.Error.WriteLine("No LinkAnnotation found on page 5.");
            }
            else
            {
                // Set the border width to 2 points. Border requires the parent annotation in its constructor.
                link.Border = new Border(link) { Width = 2 };
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
