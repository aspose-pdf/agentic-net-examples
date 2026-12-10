// Create PDF and Add Standalone Text
//
// Demonstrates how to create a new PDF document, add a page, insert a text fragment, and save the
// file using Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "Standalone.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page (the document already contains one page by default)
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment text = new TextFragment("Standalone Text");

            // Insert the text fragment into the new page
            newPage.Paragraphs.Add(text);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}