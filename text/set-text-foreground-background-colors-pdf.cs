// Set Text Foreground and Background Colors in PDF
//
// Loads an existing PDF, creates a TextFragment, applies foreground (text) and background
// (highlight) colors, adds it to the first page, and saves the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "colored_text.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired text
            TextFragment fragment = new TextFragment("Sample colored text");

            // Set foreground (text) color using Aspose.Pdf.Color
            fragment.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(0.1, 0.2, 0.8); // blue-ish

            // Set background color (highlight) using Aspose.Pdf.Color
            fragment.TextState.BackgroundColor = Aspose.Pdf.Color.LightGray;

            // Add the fragment to the first page's paragraph collection
            Page firstPage = doc.Pages[1]; // 1‑based indexing
            firstPage.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}