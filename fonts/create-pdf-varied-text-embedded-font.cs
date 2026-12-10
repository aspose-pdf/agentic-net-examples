// Create PDF with Varied Text Sizes and Embedded Font
//
// The example creates a PDF document, adds a page, embeds the Arial font, and inserts three
// TextFragment objects with different font sizes at specific positions before saving the file as
// VariedText.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "VariedText.pdf";

        // Ensure the output directory exists (handles cases where the path contains directories)
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a single page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Load a system font that is guaranteed to exist and force embedding
            // Using FindFont avoids the need for a physical .ttf file on disk.
            Font font = FontRepository.FindFont("Arial");
            font.IsEmbedded = true;

            // First TextFragment – small size
            TextFragment tf1 = new TextFragment("Small text")
            {
                TextState = { Font = font, FontSize = 12 },
                Position = new Position(50, 750)
            };
            page.Paragraphs.Add(tf1);

            // Second TextFragment – medium size
            TextFragment tf2 = new TextFragment("Medium sized text")
            {
                TextState = { Font = font, FontSize = 18 },
                Position = new Position(50, 700)
            };
            page.Paragraphs.Add(tf2);

            // Third TextFragment – large size
            TextFragment tf3 = new TextFragment("Large text")
            {
                TextState = { Font = font, FontSize = 24 },
                Position = new Position(50, 640)
            };
            page.Paragraphs.Add(tf3);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
