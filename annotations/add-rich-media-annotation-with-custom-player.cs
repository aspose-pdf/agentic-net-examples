// Add Rich Media Annotation with Custom Player to PDF
//
// Demonstrates loading a PDF, creating a RichMediaAnnotation on page 3, assigning a custom SWF
// player stream, updating the annotation, and saving the modified document.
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
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string playerPath    = "customPlayer.swf"; // path to the custom player file

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(playerPath))
        {
            Console.Error.WriteLine($"Custom player file not found: {playerPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF does not contain a third page.");
                return;
            }

            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[3];

            // Define the rectangle where the RichMedia annotation will appear
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 400, 800);

            // Create the RichMedia annotation
            RichMediaAnnotation richMedia = new RichMediaAnnotation(page, rect);

            // Assign the custom player stream (e.g., a SWF file)
            using (FileStream playerStream = File.OpenRead(playerPath))
            {
                // The CustomPlayer property expects a Stream
                richMedia.CustomPlayer = playerStream;

                // Update the annotation to apply the changes
                richMedia.Update();

                // Add the annotation to the page's annotation collection
                page.Annotations.Add(richMedia);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"RichMedia annotation added and PDF saved to '{outputPdfPath}'.");
    }
}