// Apply Axial Gradient Color to Text in PDF
//
// Shows how to load a PDF, create an axial gradient shading, use it as a pattern color space for a
// TextFragment, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing; // GradientAxialShading, Point

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an axial gradient shading definition
            var axialShading = new GradientAxialShading(Color.Red, Color.Blue)
            {
                Start = new Point(0, 0),
                End   = new Point(0, 200)
            };

            // Create a Color that uses the gradient shading as its pattern color space
            var gradientColor = new Color { PatternColorSpace = axialShading };

            // Create a text fragment and apply the gradient color to its foreground
            TextFragment tf = new TextFragment("Gradient Text");
            tf.TextState.FontSize = 24;
            tf.TextState.ForegroundColor = gradientColor;

            // Add the text fragment to the first page (1‑based indexing)
            Page page = doc.Pages[1];
            page.Paragraphs.Add(tf);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
