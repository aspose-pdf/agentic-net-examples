// Extract Background Image File Names from Page 7 to CSV
//
// Loads a PDF, accesses page 7, extracts the file names of background images from
// BackgroundArtifact objects, and writes them to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "background_images_page7.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 7 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document contains fewer than 7 pages.");
                return;
            }

            // Get page 7
            Page page = doc.Pages[7];

            // Open a CSV writer
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // Write CSV header
                writer.WriteLine("ImageFileName");

                // Iterate over all artifacts on the page
                foreach (Artifact artifact in page.Artifacts)
                {
                    // Filter only BackgroundArtifact objects
                    if (artifact is BackgroundArtifact bgArtifact)
                    {
                        // Try to obtain the image file name. BackgroundArtifact does not expose a direct
                        // file‑name property; the image (if any) is stored in the read‑only Image property.
                        // The XImage.Name property contains the internal name which, when the image was
                        // set via SetImage(string path), is the file name.
                        string fileName = null;
                        if (bgArtifact.Image != null)
                        {
                            fileName = bgArtifact.Image.Name;
                        }

                        // Write non‑empty file names to CSV, escaping quotes
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            string escaped = fileName.Replace("\"", "\"\"");
                            writer.WriteLine($"\"{escaped}\"");
                        }
                    }
                }
            }
        }

        Console.WriteLine($"CSV file created at '{csvPath}'.");
    }
}
