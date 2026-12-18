// Add Image Background to PDF Pages
//
// Demonstrates loading an image into a MemoryStream, creating a BackgroundArtifact, applying it to
// multiple PDF pages, and saving the document with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the image that will be used as background
        const string imagePath = "background.jpg";
        // Output PDF file
        const string outputPdf = "result.pdf";

        // Ensure the image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Load the image bytes once – we will reuse them for each page
        byte[] imageBytes = File.ReadAllBytes(imagePath);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add the first page and assign a background image via a BackgroundArtifact
            Page firstPage = doc.Pages.Add();
            var bgArtifact1 = new BackgroundArtifact();
            // BackgroundImage accepts a stream; we provide a fresh MemoryStream for each artifact
            bgArtifact1.BackgroundImage = new MemoryStream(imageBytes);
            firstPage.Artifacts.Add(bgArtifact1);

            // Add a second page and reuse the same image (new artifact instance)
            Page secondPage = doc.Pages.Add();
            var bgArtifact2 = new BackgroundArtifact();
            bgArtifact2.BackgroundImage = new MemoryStream(imageBytes);
            secondPage.Artifacts.Add(bgArtifact2);

            // Save the document as PDF (default format)
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
