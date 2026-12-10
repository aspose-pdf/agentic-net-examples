// Create RTL PDF with Impact Font
//
// Demonstrates how to create a PDF, set right‑to‑left reading direction, apply the Impact font to a
// text fragment, and save the document.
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
            // Set document reading direction to Right‑to‑Left (RTL)
            doc.Direction = Direction.R2L;

            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a text fragment with sample content
            TextFragment tf = new TextFragment("Sample RTL text with Impact font");

            // Set the font to Impact (must be installed on the system)
            tf.TextState.Font = FontRepository.FindFont("Impact");

            // Optionally set font size and other text properties
            tf.TextState.FontSize = 14;

            // Add the text fragment to the page
            page.Paragraphs.Add(tf);

            // Save the PDF to the specified file
            doc.Save("RTLImpact.pdf");
        }

        Console.WriteLine("PDF created and saved as RTLImpact.pdf");
    }
}
