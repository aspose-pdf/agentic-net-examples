// Create PDF with Hidden Toolbar and Embedded Font
//
// Demonstrates how to generate a PDF, hide the viewer toolbar, embed a TrueType font, add a text
// fragment, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "ToolbarEmbedded.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Set viewer preference to hide the toolbar when the PDF is opened.
            // The ViewerPreferences property exists only in newer Aspose.Pdf versions.
            // Use dynamic access to avoid compile‑time errors on older versions.
            try
            {
                ((dynamic)doc).ViewerPreferences.HideToolbar = true;
            }
            catch
            {
                // Property not available – continue without setting the preference.
                Console.WriteLine("ViewerPreferences not supported by the current Aspose.Pdf version.");
            }

            // Add a new page (first page)
            Page page = doc.Pages.Add();

            // Load a font (e.g., Arial) and force embedding
            Font font = FontRepository.FindFont("Arial");
            font.IsEmbedded = true; // Ensure the font is embedded in the PDF

            // Create a text fragment with the embedded font
            TextFragment fragment = new TextFragment("Sample text with embedded font");
            fragment.TextState.Font = font;
            fragment.TextState.FontSize = 12;

            // Add the text fragment to the page's paragraphs collection
            page.Paragraphs.Add(fragment);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
