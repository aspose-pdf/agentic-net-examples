// Apply Axial Gradient Shading to Text in PDF
//
// Shows how to load a PDF, create a TextFragment, apply an axial gradient shading as the text
// color, and save the modified document.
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
        const string outputPath = "output_shaded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired text
            TextFragment fragment = new TextFragment("Gradient Shaded Text");

            // Define an axial gradient shading (vertical gradient from blue to red)
            // GradientAxialShading has a parameterless ctor or a ctor that takes start/end colors.
            // The axis is defined by the Start and End points (Aspose.Pdf.Point).
            GradientAxialShading axialShading = new GradientAxialShading(Color.Blue, Color.Red)
            {
                Start = new Point(0, 0),          // axis start point
                End   = new Point(0, 500)         // axis end point (vertical gradient)
            };

            // Apply the shading to the text by using a Color whose PatternColorSpace is the shading.
            Color gradientColor = new Color { PatternColorSpace = axialShading };
            fragment.TextState.ForegroundColor = gradientColor;

            // Optionally set font size and position
            fragment.TextState.FontSize = 36;
            fragment.Position = new Position(100, 600);

            // Add the fragment to the first page (pages are 1‑based)
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with axial gradient shading to '{outputPath}'.");
    }
}
