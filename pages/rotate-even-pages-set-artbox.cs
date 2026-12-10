// Rotate Even Pages and Set ArtBox
//
// Loads a PDF, rotates every even-numbered page 90° clockwise, sets its ArtBox to a custom
// rectangle, and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // for Rectangle (fully qualified usage)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Process only even‑numbered pages
                if (i % 2 == 0)
                {
                    Page page = doc.Pages[i];

                    // Rotate the page 90 degrees clockwise using the Rotate property
                    page.Rotate = Rotation.on90;

                    // Set the ArtBox to the specified rectangle (llx, lly, urx, ury)
                    page.ArtBox = new Aspose.Pdf.Rectangle(20, 20, 380, 580);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
