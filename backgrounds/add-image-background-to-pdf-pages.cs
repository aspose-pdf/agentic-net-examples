// Add Background Image to PDF Pages
//
// Shows how to load an image into a MemoryStream, create a BackgroundArtifact, assign it to
// multiple PDF pages, and save the document.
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
        const string outputPdf = "output.pdf";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Load the image bytes once – we will create a fresh MemoryStream for each page
        byte[] imgBytes = File.ReadAllBytes(imagePath);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // First page with background
            Page page1 = doc.Pages.Add();
            BackgroundArtifact bgArtifact1 = new BackgroundArtifact
            {
                // BackgroundImage expects a Stream, so we supply a MemoryStream
                BackgroundImage = new MemoryStream(imgBytes)
            };
            page1.Artifacts.Add(bgArtifact1);

            // Second page with the same background image
            Page page2 = doc.Pages.Add();
            BackgroundArtifact bgArtifact2 = new BackgroundArtifact
            {
                BackgroundImage = new MemoryStream(imgBytes)
            };
            page2.Artifacts.Add(bgArtifact2);

            // Save the PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
