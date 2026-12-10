// Create PDF with Subset Helvetica Font
//
// Demonstrates how to embed a subset of the Helvetica font (via an Arial TTF substitution) into a
// PDF, add a page with text, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Path to a TrueType font file that will be embedded as a subset.
        // Ensure the file exists in the application directory.
        const string ttfPath = "arial.ttf";

        if (!File.Exists(ttfPath))
        {
            Console.Error.WriteLine($"Font file not found: {ttfPath}");
            return;
        }

        // Register the TrueType font with the repository via substitution.
        // This maps the missing "Helvetica" font name to the provided Arial TTF file.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", ttfPath));

        // Create a new PDF document.
        using (Document doc = new Document())
        {
            // Add a blank page (Pages collection is 1‑based).
            Page page = doc.Pages.Add();

            // Retrieve the font (Helvetica will actually be the Arial TTF we added).
            Font subsetFont = FontRepository.FindFont("Helvetica");
            // Enable subsetting and embedding.
            subsetFont.IsSubset = true;
            subsetFont.IsEmbedded = true;

            // Create a text fragment using the subset font.
            TextFragment tf = new TextFragment("This PDF uses a subset of the Helvetica font.");
            tf.TextState.Font = subsetFont;
            tf.TextState.FontSize = 12F;

            // Add the text fragment to the page.
            page.Paragraphs.Add(tf);

            // Save the document as a PDF file.
            doc.Save("SubsetHelvetica.pdf");
        }

        Console.WriteLine("PDF created and saved as SubsetHelvetica.pdf");
    }
}
