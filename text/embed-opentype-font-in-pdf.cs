// Embed OpenType Font in PDF and Add Text
//
// Demonstrates how to register an OpenType font from a file stream, mark it for embedding, apply it
// to a TextFragment, and save the modified PDF using Aspose.Pdf.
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
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string fontPath      = "OpenSans.otf"; // OpenType font file

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(fontPath))
        {
            Console.Error.WriteLine($"Font file not found: {fontPath}");
            return;
        }

        // Register the custom OpenType font with the FontRepository.
        // The substitution maps the font name "OpenSans" to the physical file.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("OpenSans", fontPath));

        // Retrieve the registered font and mark it for embedding.
        Font embeddedFont = FontRepository.FindFont("OpenSans");
        embeddedFont.IsEmbedded = true;

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a TextFragment and apply the embedded font.
            TextFragment fragment = new TextFragment("Hello, Aspose.Pdf with embedded OpenType font!");
            fragment.TextState.Font = embeddedFont;
            fragment.TextState.FontSize = 12;

            // Add the fragment to the first page (pages are 1‑based).
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with embedded font to '{outputPdfPath}'.");
    }
}
