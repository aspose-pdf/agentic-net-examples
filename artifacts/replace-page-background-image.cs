// Replace PDF Page Background Image via BackgroundArtifact
//
// Demonstrates loading a PDF, locating or creating a BackgroundArtifact on the second page,
// replacing its background image with a new image stream, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    // Keep a reference to the image streams so they stay alive until the document is saved.
    private static readonly List<Stream> _imageStreams = new List<Stream>();

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string newImagePath = "newBackground.jpg";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Image file not found: {newImagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based.
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            Page page = doc.Pages[2];

            // Locate an existing BackgroundArtifact on the page.
            BackgroundArtifact? bgArtifact = null;
            foreach (Artifact art in page.Artifacts)
            {
                if (art is BackgroundArtifact ba)
                {
                    bgArtifact = ba;
                    break;
                }
            }

            // If no BackgroundArtifact exists, create one and add it to the page.
            if (bgArtifact == null)
            {
                bgArtifact = new BackgroundArtifact();
                page.Artifacts.Add(bgArtifact);
            }

            // ---------------------------------------------------------------------
            // Replace the background image.
            // BackgroundArtifact.BackgroundImage expects a System.IO.Stream, not an XImage.
            // Load the image into a MemoryStream, keep the stream alive, and assign it.
            // ---------------------------------------------------------------------
            byte[] imgBytes = File.ReadAllBytes(newImagePath);
            MemoryStream imgStream = new MemoryStream(imgBytes);
            // Keep the stream reference so it is not disposed before saving.
            _imageStreams.Add(imgStream);

            bgArtifact.BackgroundImage = imgStream;

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Background image replaced and saved to '{outputPdfPath}'.");
    }
}
