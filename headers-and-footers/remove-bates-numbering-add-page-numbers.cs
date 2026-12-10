// Remove Bates Numbering Artifacts and Add Page Numbers
//
// Loads a PDF, deletes any artifacts identified as Bates numbering, then inserts sequential page
// numbers starting at 1 at the bottom center of each page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ----- Remove existing Bates numbering artifacts -----
                // Identify the artifact by its CustomType property which is set to "BatesNumbering".
                ArtifactCollection artifacts = page.Artifacts;
                var toRemove = new List<Artifact>();
                foreach (Artifact a in artifacts)
                {
                    if (a.CustomType == "BatesNumbering")
                        toRemove.Add(a);
                }
                foreach (Artifact a in toRemove)
                {
                    artifacts.Delete(a);
                }

                // ----- Add new page number (starting at 1) -----
                // Create a text fragment with the page number
                TextFragment pageNumber = new TextFragment(i.ToString());

                // Set appearance (font size, color, alignment)
                pageNumber.TextState.FontSize = 12;
                pageNumber.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                // Position the number near the bottom center of the page
                // Coordinates are measured from the lower‑left corner
                double x = page.PageInfo.Width / 2 - 10; // approximate centering
                double y = 20; // 20 points above the bottom edge
                pageNumber.Position = new Position(x, y);

                // Add the fragment to the page's paragraphs collection
                page.Paragraphs.Add(pageNumber);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
