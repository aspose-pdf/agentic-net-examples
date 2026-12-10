// Create PDF with Embedded Subsetted Tahoma Font
//
// Demonstrates how to generate a PDF, add a page, embed the Tahoma font, enable subsetting, and
// save the document as TahomaSubset.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for Font, TextFragment, FontRepository

class Program
{
    static void Main()
    {
        // Output file path
        const string outputPath = "TahomaSubset.pdf";

        // Create a new PDF document
        Document doc = new Document();

        // Add a single page to the document
        Page page = doc.Pages.Add();

        // Retrieve the Tahoma font from the system font repository
        Aspose.Pdf.Text.Font tahomaFont = FontRepository.FindFont("Tahoma");

        // Ensure the font is embedded and subsetted
        tahomaFont.IsEmbedded = true;
        tahomaFont.IsSubset = true;

        // Create a text fragment that uses the Tahoma font
        TextFragment fragment = new TextFragment("This PDF uses the embedded, subsetted Tahoma font.");
        fragment.TextState.Font = tahomaFont;
        fragment.TextState.FontSize = 12;

        // Add the text fragment to the page
        page.Paragraphs.Add(fragment);

        // Save the PDF to the specified file
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}