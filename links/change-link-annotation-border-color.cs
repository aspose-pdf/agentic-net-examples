// Change Link Annotation Border Color in PDF
//
// Shows how to locate a LinkAnnotation on the first page of a PDF, modify its border color, and
// save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("Document has no pages.");
                return;
            }

            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Find the first LinkAnnotation on the page
            LinkAnnotation linkAnno = null;
            foreach (Annotation anno in page.Annotations)
            {
                if (anno is LinkAnnotation la)
                {
                    linkAnno = la;
                    break;
                }
            }

            if (linkAnno == null)
            {
                Console.Error.WriteLine("No LinkAnnotation found on page 1.");
                return;
            }

            // Change the border color of the link annotation.
            // Use Aspose.Pdf.Color (cross‑platform) instead of System.Drawing.Color.
            linkAnno.Color = Aspose.Pdf.Color.Red;

            // Save the modified PDF. The Document.Save(string) method always writes PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotation border color updated and saved to '{outputPath}'.");
    }
}