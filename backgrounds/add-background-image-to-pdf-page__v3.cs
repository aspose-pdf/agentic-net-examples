// Add Background Image to PDF Page Using BackgroundArtifact
//
// Shows how to create a BackgroundArtifact, set its BackgroundImage from an image stream, attach it
// to a specific page, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "background.jpg";   // source image for the background
        const string outputPdf = "output.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document with two blank pages
        using (Document doc = new Document())
        {
            // Page 1 (optional content)
            doc.Pages.Add();

            // Page 2 – the page that will receive the background artifact
            Page pageTwo = doc.Pages.Add();

            // Open the image stream – it must stay open until the document is saved
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // BackgroundArtifact expects a Stream for BackgroundImage, not an Aspose.Pdf.Image
                BackgroundArtifact bgArtifact = new BackgroundArtifact
                {
                    BackgroundImage = imgStream
                };

                // Attach the artifact to page two
                pageTwo.Artifacts.Add(bgArtifact);

                // Save the resulting PDF while the stream is still alive
                doc.Save(outputPdf);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
