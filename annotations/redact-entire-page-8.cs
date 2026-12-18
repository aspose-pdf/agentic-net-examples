// Add Redaction Annotation to Page 8
//
// Demonstrates how to load a PDF, create a redaction annotation that covers the entire eighth page,
// set its Repeat property to false, and save the modified document.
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
            // Ensure the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Document does not contain page 8.");
                return;
            }

            // Get page 8
            Page page = doc.Pages[8];

            // Determine page dimensions
            double pageWidth  = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // Create a rectangle that covers the whole page (lower‑left = 0,0)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(0, 0, pageWidth, pageHeight);

            // Create the redaction annotation
            RedactionAnnotation redaction = new RedactionAnnotation(page, rect)
            {
                // Do not repeat the redaction on subsequent pages
                Repeat = false
            };

            // Add the annotation to the page
            page.Annotations.Add(redaction);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redaction annotation added and saved to '{outputPath}'.");
    }
}