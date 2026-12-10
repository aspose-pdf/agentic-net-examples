// Create a Three-Page PDF with Text using Aspose.Pdf
//
// Shows how to create a PDF document, add three pages, insert distinct text on each page using
// TextFragment, and save the result as a PDF file.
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
        // Ensure output directory exists
        const string outputPath = "ThreePages.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add three pages to the document
            doc.Pages.Add(); // Page 1
            doc.Pages.Add(); // Page 2
            doc.Pages.Add(); // Page 3

            // Insert distinct text on each page using TextFragment
            // Page indexing in Aspose.Pdf is 1‑based
            TextFragment tf1 = new TextFragment("This is the first page.");
            doc.Pages[1].Paragraphs.Add(tf1);

            TextFragment tf2 = new TextFragment("Second page content goes here.");
            doc.Pages[2].Paragraphs.Add(tf2);

            TextFragment tf3 = new TextFragment("Third page with its own text.");
            doc.Pages[3].Paragraphs.Add(tf3);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created and saved as '{outputPath}'.");
    }
}