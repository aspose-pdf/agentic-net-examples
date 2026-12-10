// Create PDF with Embedded System Font
//
// Shows how to embed a system font such as Arial into a PDF using Aspose.Pdf and save the resulting
// document.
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
        const string outputPath = "EmbeddedFont.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Retrieve a system font (e.g., Arial) from the font repository
            Font systemFont = FontRepository.FindFont("Arial");
            // Ensure the font is embedded in the PDF
            systemFont.IsEmbedded = true;

            // Create a text fragment and assign the embedded font
            TextFragment fragment = new TextFragment("This text uses an embedded system font.");
            fragment.TextState.Font = systemFont;
            fragment.TextState.FontSize = 14;

            // Add the text fragment to the page
            page.Paragraphs.Add(fragment);

            // Save the PDF; since the extension is .pdf, no SaveOptions are required
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with embedded font to '{outputPath}'.");
    }
}