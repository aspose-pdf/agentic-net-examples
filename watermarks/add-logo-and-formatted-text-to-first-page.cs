// Add Logo and Formatted Text to First PDF Page
//
// The example loads an existing PDF, places a logo image on the first page, and adds three lines of
// text where the third line uses a custom font and color. It then saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string logoImage = "logo.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        if (!File.Exists(logoImage))
        {
            Console.Error.WriteLine($"Logo image not found: {logoImage}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // ------------------------------------------------------------
            // 1. Add the logo image to the first page (similar to BindLogo)
            // ------------------------------------------------------------
            ImageStamp logoStamp = new ImageStamp(logoImage)
            {
                // Position the logo – adjust as needed
                XIndent = 20,
                YIndent = doc.Pages[1].PageInfo.Height - 20, // from top
                Width = 100,
                Height = 50,
                // Keep the image on top of existing content
                Background = false,
                Opacity = 1.0
            };
            doc.Pages[1].AddStamp(logoStamp);

            // ------------------------------------------------------------
            // 2. Create formatted text (three lines) and add it to the page
            // ------------------------------------------------------------
            // First line – default formatting
            TextFragment line1 = new TextFragment("First line");

            // Second line – default formatting, prepend a newline for separation
            TextFragment line2 = new TextFragment("\nSecond line");

            // Third line – custom font and color
            TextFragment line3 = new TextFragment("\nThird line");
            line3.TextState.Font = FontRepository.FindFont("Arial");
            // Color.FromRgb expects values in the range 0‑1
            line3.TextState.ForegroundColor = Color.FromRgb(0.2, 0.5, 0.8);

            // Add the fragments to the first page. They will appear in the order added.
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(line1);
            firstPage.Paragraphs.Add(line2);
            firstPage.Paragraphs.Add(line3);

            // ------------------------------------------------------------
            // 3. Save the modified PDF
            // ------------------------------------------------------------
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
