// Add Background Image to PDF Page
//
// Demonstrates opening an existing PDF with Aspose.Pdf, creating a BackgroundArtifact from an image
// stream, attaching it to page three, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string backgroundPath = "background.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(backgroundPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least three pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The PDF contains fewer than three pages.");
                return;
            }

            // Load the image into a stream that lives until the document is saved
            byte[] imgBytes = File.ReadAllBytes(backgroundPath);
            using (MemoryStream imgStream = new MemoryStream(imgBytes))
            {
                // Create a BackgroundArtifact and assign the image stream
                BackgroundArtifact bgArtifact = new BackgroundArtifact
                {
                    BackgroundImage = imgStream
                };

                // Add the artifact to page three
                doc.Pages[3].Artifacts.Add(bgArtifact);

                // Save the modified PDF
                doc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"Background image added to page 3 and saved as '{outputPdfPath}'.");
    }
}
