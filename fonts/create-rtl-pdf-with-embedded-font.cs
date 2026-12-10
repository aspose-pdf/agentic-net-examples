// Create RTL PDF with Embedded Font
//
// Demonstrates how to generate a PDF with right‑to‑left reading direction, embed a TrueType font
// via substitution, and add Arabic text to a page.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Paths (adjust as needed)
        const string outputPath = "RTLEmbedded.pdf";
        const string fontPath   = "arial.ttf"; // Ensure this TrueType font file exists

        // Register the TrueType font via substitution (no AddFont method in recent versions)
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", fontPath));

        // Retrieve the font and force embedding
        Font font = FontRepository.FindFont("Arial");
        font.IsEmbedded = true;

        // Create a new PDF document inside a using block for proper disposal
        using (Document doc = new Document())
        {
            // Set document reading direction to Right‑to‑Left (enum value is R2L)
            doc.Direction = Direction.R2L;

            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a text fragment to demonstrate the embedded font
            TextFragment tf = new TextFragment("مثال على نص RTL مع خط مدمج");
            tf.TextState.Font = font;
            tf.TextState.FontSize = 14;
            tf.TextState.ForegroundColor = Color.Black; // Aspose.Pdf.Color

            // Add the text fragment to the page
            page.Paragraphs.Add(tf);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
