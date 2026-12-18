// Set Background Image on Page Five of PDF
//
// Demonstrates how to create a BackgroundArtifact, assign an image stream as its background, add it
// to the fifth page of a PDF, and save the document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";
        const string imagePath  = "background.jpg";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure it has at least five pages.
        using (Document doc = new Document())
        {
            // Add pages until we have page 5 (Aspose.Pdf uses 1‑based indexing).
            while (doc.Pages.Count < 5)
                doc.Pages.Add();

            // Load the image bytes and keep the stream open until the document is saved.
            byte[] imgBytes = File.ReadAllBytes(imagePath);
            using (MemoryStream imgStream = new MemoryStream(imgBytes))
            {
                // Create the background artifact.
                BackgroundArtifact bgArtifact = new BackgroundArtifact();

                // Assign the image stream directly to the artifact's BackgroundImage property.
                bgArtifact.BackgroundImage = imgStream;

                // Add the artifact to page 5.
                Page pageFive = doc.Pages[5];
                pageFive.Artifacts.Add(bgArtifact);

                // Save the PDF while the image stream is still open.
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
