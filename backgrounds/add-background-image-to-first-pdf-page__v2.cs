// Add Background Image to First PDF Page
//
// Demonstrates loading an image into a MemoryStream, creating a BackgroundArtifact with that image,
// attaching it to the first page of a PDF, adding a second page without a background, and saving
// the document while the stream remains open.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "background.jpg";
        const string outputPath = "result.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the image bytes once – this avoids keeping a FileStream open for the whole PDF lifetime.
        byte[] imgBytes = File.ReadAllBytes(imagePath);

        // Create a new PDF document.
        using (Document doc = new Document())
        {
            // ----- Page 1 – with background -----
            Page firstPage = doc.Pages.Add();

            // The image stream must stay alive until the document is saved, therefore we use a MemoryStream
            // inside the same using block that performs the Save.
            using (MemoryStream imgStream = new MemoryStream(imgBytes))
            {
                // Attach the background artifact directly with the image stream.
                BackgroundArtifact background = new BackgroundArtifact
                {
                    BackgroundImage = imgStream // BackgroundImage expects a System.IO.Stream
                };

                // Attach the artifact to the first page.
                firstPage.Artifacts.Add(background);

                // ----- Page 2 – without background -----
                doc.Pages.Add();

                // Save while the image stream is still open.
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
