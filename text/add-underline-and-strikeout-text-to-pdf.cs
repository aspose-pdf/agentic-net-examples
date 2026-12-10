// Add Underline and Strikeout Text to PDF
//
// Demonstrates loading a PDF, creating a TextFragment with both underline and strike‑out
// formatting, adding it to a page, and saving the document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a TextFragment with the desired content
            TextFragment fragment = new TextFragment("Underlined and Strikethrough text");

            // Configure the text state: enable both underline and strike‑out
            fragment.TextState.Underline = true;
            fragment.TextState.StrikeOut = true; // corrected property name (capital O)

            // Set font size (float literal) and color
            fragment.TextState.FontSize = 12F; // float literal required
            fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
