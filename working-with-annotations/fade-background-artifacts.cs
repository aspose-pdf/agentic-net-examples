// Fade Background Artifacts in PDF
//
// Loads a PDF, iterates over each page's artifacts, and sets the opacity of all background
// artifacts to 40% to create a faded effect, then saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Working with annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_faded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Ensure the page has artifacts before iterating
                    if (page.Artifacts != null)
                    {
                        foreach (Artifact artifact in page.Artifacts)
                        {
                            // Target only background artifacts
                            if (artifact is BackgroundArtifact bgArtifact)
                            {
                                // Set opacity to 40% (value range 0.0‑1.0)
                                bgArtifact.Opacity = 0.4f;
                            }
                        }
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Faded PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}