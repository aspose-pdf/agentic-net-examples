// Add Image Background to PDF Page
//
// Demonstrates loading an image stream, creating a BackgroundArtifact, assigning it as the
// background of the first PDF page, and saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "image.jpg";
        const string outputPdf = "output.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document and add a blank page (page indexing is 1‑based)
        using (Document doc = new Document())
        {
            doc.Pages.Add(); // adds page 1

            // Load the image into a memory stream – BackgroundArtifact expects a Stream, not an XImage
            byte[] imgBytes = File.ReadAllBytes(imagePath);
            using (MemoryStream imgStream = new MemoryStream(imgBytes))
            {
                // Create a BackgroundArtifact and assign the image stream as its background
                BackgroundArtifact bgArtifact = new BackgroundArtifact
                {
                    BackgroundImage = imgStream
                };

                // Attach the artifact to page 1
                doc.Pages[1].Artifacts.Add(bgArtifact);

                // Save the resulting PDF while the stream is still open
                doc.Save(outputPdf);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
