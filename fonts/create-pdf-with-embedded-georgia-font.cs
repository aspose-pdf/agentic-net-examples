// Create PDF with Embedded Georgia Font
//
// Shows how to create a PDF, add a page, embed the Georgia font, and save the document as
// GeorgiaEmbedded.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a text fragment that will use the Georgia font
            TextFragment fragment = new TextFragment("Sample text with embedded Georgia font.");

            // Locate the Georgia font on the system
            Font georgiaFont = FontRepository.FindFont("Georgia");
            if (georgiaFont == null)
                throw new InvalidOperationException("Georgia font not found on the system.");

            // Mark the font to be embedded in the PDF
            georgiaFont.IsEmbedded = true;

            // Apply the font to the text fragment
            fragment.TextState.Font = georgiaFont;
            fragment.TextState.FontSize = 12; // optional size

            // Add the text fragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the PDF with the embedded Georgia font
            doc.Save("GeorgiaEmbedded.pdf");
        }

        Console.WriteLine("PDF created and saved as GeorgiaEmbedded.pdf");
    }
}