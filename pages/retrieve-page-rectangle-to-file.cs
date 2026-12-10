// Retrieve Page Rectangle and Save to File
//
// Demonstrates how to add a page with a TextFragment, obtain the page's rectangle (media box) and
// write the rectangle coordinates to a text file, then save the PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPdfPath = "output.pdf";
        const string rectInfoPath   = "page_rect.txt";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Add a TextFragment to the page
            TextFragment tf = new TextFragment("Sample text");
            page.Paragraphs.Add(tf);

            // Retrieve the page rectangle (coordinates of the media box)
            Aspose.Pdf.Rectangle rect = page.Rect;

            // Format rectangle data
            string rectData = $"LLX={rect.LLX}, LLY={rect.LLY}, URX={rect.URX}, URY={rect.URY}";

            // Write rectangle information to a text file
            File.WriteAllText(rectInfoPath, rectData);

            // Save the PDF document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Page rectangle written to '{rectInfoPath}'.");
    }
}