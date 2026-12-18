// Add Rich Media Annotation with Poster Image to PDF
//
// Demonstrates how to load a PDF, create a RichMediaAnnotation on page 3, set a poster image using
// SetPoster, update the annotation, and save the modified document.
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
        const string posterPath = "poster.jpg"; // image to use as poster

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(posterPath))
        {
            Console.Error.WriteLine($"Poster image not found: {posterPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a third page.");
                return;
            }

            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[3];

            // Define the rectangle where the annotation will appear (llx, lly, urx, ury)
            // Adjust coordinates as needed; here we place a 200x150 box at (100,500)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 650);

            // Create the RichMediaAnnotation on the specified page and rectangle
            RichMediaAnnotation richMedia = new RichMediaAnnotation(page, rect);

            // Set the poster image that will be displayed before activation.
            // SetPoster expects a Stream, so open the image file as a FileStream.
            using (FileStream posterStream = File.OpenRead(posterPath))
            {
                richMedia.SetPoster(posterStream);
                // Apply changes to the annotation after setting the poster.
                richMedia.Update();
            }

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(richMedia);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"RichMediaAnnotation added and PDF saved to '{outputPath}'.");
    }
}
