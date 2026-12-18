// Extract Background Artifact Images from PDF Page
//
// Loads a PDF, iterates over the artifacts on page three, extracts any background images, and saves
// them as PNG files to a specified folder.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Page indexing in Aspose.Pdf is 1‑based; page three is at index 3
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            Page pageThree = doc.Pages[3];

            int imageIndex = 1;
            // Iterate over all artifacts on the page
            foreach (Artifact artifact in pageThree.Artifacts)
            {
                // Process only background artifacts that contain an image
                if (artifact is BackgroundArtifact bgArtifact && bgArtifact.Image != null)
                {
                    // The Image property returns an XImage instance
                    Aspose.Pdf.XImage img = bgArtifact.Image;

                    // Build a unique file name for each extracted image
                    string imagePath = Path.Combine(outputFolder, $"Page3_BackgroundImage_{imageIndex}.png");

                    // XImage.Save expects a Stream, not a file path
                    using (FileStream fs = new FileStream(imagePath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs);
                    }

                    Console.WriteLine($"Saved image {imageIndex} to '{imagePath}'");
                    imageIndex++;
                }
            }

            if (imageIndex == 1)
            {
                Console.WriteLine("No background images were found on page three.");
            }
        }
    }
}
