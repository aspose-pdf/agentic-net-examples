// Add Background Image to a PDF Page
//
// Demonstrates loading an image stream, creating a BackgroundArtifact with opacity, attaching it to
// page four of a PDF, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // Image class lives here

class Program
{
    static void Main()
    {
        const string pdfPath    = "input.pdf";
        const string imagePath  = "background.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Open the PDF document; using ensures deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Load the image as a stream; keep the stream open until the document is saved
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // BackgroundArtifact expects a Stream for the background image
                BackgroundArtifact bgArtifact = new BackgroundArtifact
                {
                    BackgroundImage = imgStream, // assign the stream directly
                    Opacity = 0.3 // 30% opacity
                };

                // Attach the artifact to page 4 (Aspose.Pdf uses 1‑based page indexing)
                if (doc.Pages.Count >= 4)
                {
                    doc.Pages[4].Artifacts.Add(bgArtifact);
                }
                else
                {
                    Console.Error.WriteLine("The document has fewer than 4 pages.");
                }

                // Save the modified PDF while the image stream is still alive
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved with background artifact to '{outputPath}'.");
    }
}
