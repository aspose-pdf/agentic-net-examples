// Adjust Character Spacing of a TextFragment in a PDF
//
// Loads an existing PDF, creates a TextFragment, sets its character spacing to two points, adds it
// to the first page with TextBuilder, and saves the result.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure at least one page exists
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a TextFragment with the desired text
            TextFragment fragment = new TextFragment("Sample text with character spacing");

            // Set character spacing to 2 points (float literal)
            fragment.TextState.CharacterSpacing = 2.0f; // points

            // Optional: set font and size (FontSize is a float, use suffix)
            fragment.TextState.Font = FontRepository.FindFont("Arial");
            fragment.TextState.FontSize = 12.0f;

            // Add the fragment to the page using TextBuilder
            TextBuilder builder = new TextBuilder(page);
            builder.AppendText(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with adjusted character spacing to '{outputPath}'.");
    }
}
