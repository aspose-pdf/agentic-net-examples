// Add Centered Multi-Line Text Stamp to PDF Page
//
// Shows how to load a PDF, create a centered multi-line TextStamp on the second page, and save the
// updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a page 2.");
                return;
            }

            // Create a TextStamp with multi‑line content
            TextStamp stamp = new TextStamp("First line\nSecond line\nThird line")
            {
                // Center the stamp horizontally and vertically on the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                Background = false,
                Opacity    = 0.8
            };

            // TextState is read‑only – configure its members after the stamp is created
            stamp.TextState.Font = FontRepository.FindFont("Arial");
            stamp.TextState.FontSize = 14;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Color.Black; // optional colour

            // Apply the stamp to page 2 (pages are 1‑based)
            Page page2 = doc.Pages[2];
            page2.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
