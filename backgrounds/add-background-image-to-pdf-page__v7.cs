// Apply Background Image to PDF Page
//
// Loads a PDF, creates a BackgroundArtifact with an image stream, attaches it to page 6, and saves
// the document with the background applied.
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
        const string backgroundImgPath = "background.png";
        const string outputPdfPath = "output_with_background.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(backgroundImgPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImgPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least six pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document does not contain a page 6.");
                return;
            }

            // Open the image stream and keep it alive until the document is saved.
            using (FileStream imgStream = File.OpenRead(backgroundImgPath))
            {
                // Create the background artifact and assign the image stream directly.
                BackgroundArtifact bgArtifact = new BackgroundArtifact
                {
                    BackgroundImage = imgStream // BackgroundImage expects a System.IO.Stream
                };

                // Attach the background artifact to page 6.
                doc.Pages[6].Artifacts.Add(bgArtifact);

                // Save the modified PDF while the image stream is still open.
                doc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"PDF saved with background applied: {outputPdfPath}");
    }
}
