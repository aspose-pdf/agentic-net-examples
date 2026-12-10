// Add Styled Text with Embedded OTF Font to PDF
//
// Demonstrates loading a PDF, embedding a custom OTF font, applying it to a TextFragment with
// styling, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fontPath   = "customfont.otf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(fontPath))
        {
            Console.Error.WriteLine($"Font file not found: {fontPath}");
            return;
        }

        // Load the existing PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Load the custom OTF font and mark it for embedding
            Font customFont = FontRepository.OpenFont(fontPath);
            customFont.IsEmbedded = true;

            // Create a styled TextFragment and apply the embedded font
            TextFragment fragment = new TextFragment("Sample text using embedded OTF font");
            fragment.TextState.Font = customFont;
            fragment.TextState.FontSize = 14;
            fragment.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(0.0, 0.0, 0.8); // dark blue

            // Add the fragment to the first page (1‑based indexing)
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with embedded font to '{outputPath}'.");
    }
}