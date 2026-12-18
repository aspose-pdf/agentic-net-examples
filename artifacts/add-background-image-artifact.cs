// Add Background Image to First PDF Page
//
// Demonstrates loading a PDF, creating a BackgroundArtifact with an image stream, adding it to the
// first page, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string imagePath = "background.jpg";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Background image not found: {imagePath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Ensure the document has at least one page
                if (doc.Pages.Count < 1)
                {
                    Console.Error.WriteLine("The PDF contains no pages.");
                    return;
                }

                // Get the first page (1‑based indexing)
                Page page = doc.Pages[1];

                // Create a BackgroundArtifact and assign the background image via a stream.
                // BackgroundArtifact has only a parameterless constructor; its BackgroundImage property
                // accepts a Stream (the image data). The stream must stay alive until the document is saved.
                using (FileStream imgStream = File.OpenRead(imagePath))
                {
                    BackgroundArtifact background = new BackgroundArtifact();
                    background.BackgroundImage = imgStream; // assign image stream
                    // Optional: set opacity, alignment, etc.
                    // background.Opacity = 0.8;
                    page.Artifacts.Add(background);

                    // Save the modified PDF while the image stream is still open
                    doc.Save(outputPdfPath);
                }
            }

            Console.WriteLine($"PDF saved with background artifact to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
