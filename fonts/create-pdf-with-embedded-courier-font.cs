// Create PDF with Embedded Courier Font
//
// Shows how to generate a PDF, add a page, insert a TextFragment using the Courier font, embed the
// font, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "CourierEmbedded.pdf";

        // Use a using block for deterministic disposal of the Document
        using (Document doc = new Document())
        {
            // Add a new page
            Page page = doc.Pages.Add();

            // Create the text fragment
            TextFragment fragment = new TextFragment("Hello, Courier font!");

            // Retrieve the Courier font and mark it for embedding
            Font courier = FontRepository.FindFont("Courier");
            if (courier != null)
            {
                // Font.IsEmbedded is the correct way to request embedding
                courier.IsEmbedded = true;
            }

            // Apply the font and other text properties
            fragment.TextState.Font = courier;
            fragment.TextState.FontSize = 12;

            // Add the fragment to the page
            page.Paragraphs.Add(fragment);

            // Save the PDF (PDF is the default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
