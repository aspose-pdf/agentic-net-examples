// Subset All Fonts in a PDF Document
//
// Creates a PDF, adds a text fragment, then uses FontUtilities.SubsetFonts with SubsetAllFonts to
// embed only the glyphs actually used before saving the file.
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
        const string outputPath = "SubsetFonts.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // Add some text to ensure fonts are used
            TextFragment tf = new TextFragment("Sample text with default font.");
            // Position the text (optional)
            tf.Position = new Position(100, 700);
            page.Paragraphs.Add(tf);

            // Subset all fonts used in the document
            // This reduces the embedded font data to only the glyphs actually needed
            doc.FontUtilities.SubsetFonts(FontSubsetStrategy.SubsetAllFonts);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}