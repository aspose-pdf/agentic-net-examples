// Create PDF and Add Initial Text
//
// Demonstrates how to create a new PDF document, add a page, insert a text fragment, and save the
// file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "InitialText.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page (Document() already contains one page, but this ensures a fresh page)
            Page page = doc.Pages.Add();

            // Insert the desired text using a TextFragment
            TextFragment text = new TextFragment("Initial Text");
            page.Paragraphs.Add(text);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}