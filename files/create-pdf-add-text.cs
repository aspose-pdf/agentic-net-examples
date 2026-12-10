// Create PDF and Add Text with Aspose.Pdf
//
// Demonstrates how to create a new PDF document, add a page, insert a text fragment, and save the
// file using Aspose.Pdf for .NET.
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
        const string outputPath = "FinalText.pdf";

        // Ensure the Document is disposed properly
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment text = new TextFragment("Final Text");

            // Add the text fragment to the page's paragraph collection
            page.Paragraphs.Add(text);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}