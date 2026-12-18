// Set Link Annotation Color to Blue on Page 7
//
// The example loads a PDF, locates the first LinkAnnotation on page 7, changes its color to blue,
// and saves the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 7 is accessed with index 7
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document has fewer than 7 pages.");
                return;
            }

            Page page7 = doc.Pages[7];

            // Find the first LinkAnnotation on page 7
            LinkAnnotation linkAnno = null;
            foreach (Annotation anno in page7.Annotations)
            {
                if (anno is LinkAnnotation la)
                {
                    linkAnno = la;
                    break;
                }
            }

            if (linkAnno == null)
            {
                Console.Error.WriteLine("No LinkAnnotation found on page 7.");
            }
            else
            {
                // Set the annotation color to blue using Aspose.Pdf.Color (cross‑platform)
                linkAnno.Color = Aspose.Pdf.Color.Blue;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}