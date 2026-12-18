// Add Same Background Image to Multiple PDF Pages
//
// Demonstrates how to attach a single background image to several pages of a PDF using Aspose.Pdf's
// BackgroundArtifact and then save the document.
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
        const string backgroundImagePath = "background.jpg";

        if (!File.Exists(backgroundImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImagePath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add three pages, each with the same background image via a BackgroundArtifact
            for (int i = 0; i < 3; i++)
            {
                Page page = doc.Pages.Add();

                // Create a background artifact for the page
                BackgroundArtifact bgArtifact = new BackgroundArtifact();
                // Assign the background image (stream) – BackgroundImage is writable
                using (FileStream imgStream = File.OpenRead(backgroundImagePath))
                {
                    bgArtifact.BackgroundImage = imgStream;
                }
                // Optional: set opacity or other visual properties
                bgArtifact.Opacity = 1.0;

                // Attach the artifact to the page
                page.Artifacts.Add(bgArtifact);
            }

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with background image saved to '{outputPath}'.");
    }
}
