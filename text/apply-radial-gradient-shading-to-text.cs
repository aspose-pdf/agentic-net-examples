// Apply Radial Gradient Shading to Text in PDF
//
// Loads a PDF, creates a TextFragment, applies a radial gradient shading as the text's foreground
// color, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing; // GradientRadialShading resides here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_shaded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a text fragment to display on the first page
            TextFragment tf = new TextFragment("Radial Gradient Text");
            tf.TextState.FontSize = 48;
            tf.TextState.Font = FontRepository.FindFont("Arial");

            // Define a radial gradient shading
            // Constructor takes start and end colors. Position and radii are set via properties.
            GradientRadialShading radialShading = new GradientRadialShading(
                Color.FromRgb(0.0, 0.5, 1.0), // Light blue at center
                Color.FromRgb(1.0, 0.0, 0.0)  // Red at outer edge
            );
            radialShading.Start = new Point(0, 0);          // Center of inner circle
            radialShading.End = new Point(0, 0);            // Center of outer circle (same as inner for concentric circles)
            radialShading.StartingRadius = 0;              // Inner radius
            radialShading.EndingRadius = 200;              // Outer radius

            // Apply the shading to the text fragment by assigning it to the foreground color's pattern.
            tf.TextState.ForegroundColor = new Color { PatternColorSpace = radialShading };

            // Position the text fragment on the page (optional)
            tf.Position = new Position(100, 600); // X=100, Y=600

            // Add the fragment to the first page's paragraph collection
            doc.Pages[1].Paragraphs.Add(tf);

            // Save the modified PDF (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with radial gradient shading: {outputPath}");
    }
}
