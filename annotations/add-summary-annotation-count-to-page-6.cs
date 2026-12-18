// Add Summary FreeTextAnnotation to Page Six
//
// The example opens a PDF, retrieves page six, counts its existing annotations, adds a
// FreeTextAnnotation summarizing that count, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.Drawing;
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

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least six pages (1‑based indexing)
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("Document contains fewer than 6 pages.");
                return;
            }

            // Retrieve page six
            Page pageSix = doc.Pages[6];

            // Count existing annotations on page six
            int annotationCount = pageSix.Annotations.Count;

            // Define rectangle for the new FreeTextAnnotation (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the DefaultAppearance required by FreeTextAnnotation
            var appearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Black);

            // Create the summary FreeTextAnnotation (page, rectangle, appearance)
            FreeTextAnnotation summary = new FreeTextAnnotation(pageSix, rect, appearance)
            {
                Title = "Summary",
                Contents = $"Total annotations on this page: {annotationCount}",
                Color = Aspose.Pdf.Color.LightYellow // background colour of the annotation
            };

            // Add the annotation to the page
            pageSix.Annotations.Add(summary);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}
