// Apply Radial Gradient Pattern Color to Text in PDF
//
// Demonstrates loading a PDF, creating a TextFragment, defining a radial gradient pattern color
// space, applying it to the text's foreground, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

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
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a text fragment and set its position on the page
            TextFragment tf = new TextFragment("Sample Text");
            tf.Position = new Position(100, 500); // X=100, Y=500

            // Define a radial gradient using GradientRadialShading
            var radialShading = new GradientRadialShading(
                Color.FromRgb(1, 0, 0), // Red
                Color.FromRgb(0, 0, 1)  // Blue
            )
            {
                // Center of the gradient (same point for start and end because we only need a radial fill)
                Start = new Point(200, 200),
                End = new Point(200, 200),
                // Radii of the inner and outer circles
                StartingRadius = 0,
                EndingRadius = 100
            };

            // Apply the gradient as the fill color of the text fragment.
            // Use ForegroundColor (not FillColor) – TextFragmentState does not expose FillColor.
            tf.TextState.ForegroundColor = new Color { PatternColorSpace = radialShading };

            // Add the text fragment to the page
            page.Paragraphs.Add(tf);

            // Save the modified PDF (PDF format, no extra SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
