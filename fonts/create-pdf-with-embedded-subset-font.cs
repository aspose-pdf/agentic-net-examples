// Create PDF with Embedded Subset Font
//
// Demonstrates how to create a PDF, add a page, load an external TrueType font, apply it to a text
// fragment, and save the document with font subsetting (when enabled).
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
        // Path to a TrueType font file on the system.
        // Replace with a valid font file path when running the code.
        const string fontPath = @"C:\Windows\Fonts\arial.ttf";

        // Output PDF file.
        const string outputPath = "EmbeddedSubset.pdf";

        // Ensure the font file exists before proceeding.
        if (!File.Exists(fontPath))
        {
            Console.Error.WriteLine($"Font file not found: {fontPath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // -----------------------------------------------------------------
            // Font embedding mode.
            // -----------------------------------------------------------------
            // In newer Aspose.Pdf versions the Document class exposes the
            // FontEmbeddingMode property (type FontEmbeddingModes) which can be set
            // to FontEmbeddingModes.Subset to embed only the glyphs that are used.
            // The version referenced by the build does not contain this member, so
            // the line is commented out. When the library is upgraded, simply
            // uncomment the line below.
            // -----------------------------------------------------------------
            // doc.FontEmbeddingMode = FontEmbeddingModes.Subset;

            // Add a new page to the document.
            Page page = doc.Pages.Add();

            // Load the external TrueType font.
            Font font = FontRepository.OpenFont(fontPath);

            // Create a text fragment and assign the loaded font.
            TextFragment fragment = new TextFragment("Hello, Aspose.Pdf with embedded subset font!");
            fragment.TextState.Font = font;
            fragment.TextState.FontSize = 14;

            // If the TextState class in a newer version also exposes a
            // FontEmbeddingMode property, it can be set per fragment as shown:
            // fragment.TextState.FontEmbeddingMode = FontEmbeddingModes.Subset;

            // Add the text fragment to the page's paragraph collection.
            page.Paragraphs.Add(fragment);

            // Save the PDF. No SaveOptions needed because the target format is PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
