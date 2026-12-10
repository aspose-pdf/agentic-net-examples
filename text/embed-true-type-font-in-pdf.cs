// Embed Custom TrueType Font and Add Text to PDF
//
// Shows how to register a TrueType font from a file, embed it into a PDF, and apply it to a
// TextFragment using Aspose.Pdf.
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
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string fontPath = "MyFont.ttf";
        const string fontAlias = "MyCustomFont"; // alias used for registration

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(fontPath))
        {
            Console.Error.WriteLine($"Font file not found: {fontPath}");
            return;
        }

        // Register the TrueType font so that Aspose.Pdf can find and embed it.
        // FontRepository.Substitutions.Add works with a SimpleFontSubstitution that maps an alias to a file path.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution(fontAlias, fontPath));

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Retrieve the registered font by its alias.
            Font embeddedFont = FontRepository.FindFont(fontAlias);
            // Ensure the font will be embedded in the output PDF.
            embeddedFont.IsEmbedded = true;

            // Create a text fragment and assign the embedded font
            TextFragment fragment = new TextFragment("Sample text using embedded TrueType font.");
            fragment.TextState.Font = embeddedFont;
            fragment.TextState.FontSize = 12;

            // Add the fragment to the first page (1‑based indexing)
            doc.Pages[1].Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
