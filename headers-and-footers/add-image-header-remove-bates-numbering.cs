// Add Image Header and Remove Bates Numbering from PDF
//
// Loads a PDF, deletes all page artifacts (including Bates numbering), adds a centered image header
// to each page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string headerImagePath = "header.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ----- Remove Bates numbering artifacts -----
                // Aspose.Pdf version used does not expose a specific enum value for Bates numbering.
                // To guarantee removal, delete all artifacts on the page. If a more selective approach
                // is required, replace the condition with a string check on artifact.Subtype.ToString().
                for (int j = page.Artifacts.Count; j >= 1; j--)
                {
                    page.Artifacts.Delete(j);
                }

                // ----- Add image header to the page -----
                // Create an ImageStamp for the header image
                ImageStamp headerStamp = new ImageStamp(headerImagePath)
                {
                    // Position the stamp at the top of the page
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Top,
                    // Optional: set a margin from the top edge
                    TopMargin = 10,
                    // Ensure the image is not placed behind existing content
                    Background = false
                };

                // Apply the stamp to the current page
                page.AddStamp(headerStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
