// Set Background Image for PDF Page
//
// Shows how to load an image into a memory stream, create a BackgroundArtifact, assign the image as
// the page background, and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPdfPath = "output.pdf";
        const string imagePath = "background.jpg";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the image into a memory stream – the stream must stay open until the document is saved
        byte[] imgBytes = File.ReadAllBytes(imagePath);
        using (MemoryStream imgStream = new MemoryStream(imgBytes))
        {
            // Create a new PDF document
            using (Document doc = new Document())
            {
                // Add a blank page that will host the background artifact
                Page page = doc.Pages.Add();

                // Create the background artifact and assign the image stream
                BackgroundArtifact bgArtifact = new BackgroundArtifact
                {
                    BackgroundImage = imgStream // BackgroundImage expects a System.IO.Stream
                };

                // Add the artifact to the page
                page.Artifacts.Add(bgArtifact);

                // Save the PDF – the stream remains open until here
                doc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
    }
}
