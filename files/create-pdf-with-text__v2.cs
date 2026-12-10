// Create a PDF and Add Text with Aspose.Pdf
//
// Demonstrates how to create a new PDF document, add a single page, insert a text fragment, and
// save the file using Aspose.Pdf for .NET.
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
        const string outputPath = "LoremIpsum.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to the document
            Page page = doc.Pages.Add();

            // Create a text fragment containing the desired text
            TextFragment text = new TextFragment("Lorem Ipsum");

            // Add the text fragment to the page's paragraph collection
            page.Paragraphs.Add(text);

            // Save the document as a PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}