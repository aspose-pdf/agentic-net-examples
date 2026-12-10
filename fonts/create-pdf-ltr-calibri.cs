// Create PDF with LTR Direction and Calibri Font
//
// Demonstrates how to create a PDF, set its reading direction to left‑to‑right, apply the Calibri
// font to text, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Set the document reading direction to Left‑to‑Right (default)
            doc.Direction = Direction.L2R;

            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a text fragment with sample content
            TextFragment fragment = new TextFragment("Hello, Aspose.Pdf!");

            // Set the font of the text fragment to Calibri
            fragment.TextState.Font = FontRepository.FindFont("Calibri");

            // Add the text fragment to the page
            page.Paragraphs.Add(fragment);

            // Save the PDF as LTRCalibri.pdf
            doc.Save("LTRCalibri.pdf");
        }

        Console.WriteLine("PDF created and saved as LTRCalibri.pdf");
    }
}