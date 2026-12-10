// Create a Two-Page PDF with Text Lines
//
// Demonstrates how to create a PDF document, add two pages, insert a line of text on each page, and
// save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "TwoLinesContent.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Remove the default page (if any) to start with a clean collection
            doc.Pages.Clear();

            // Add the first page and insert the first line of text
            Page firstPage = doc.Pages.Add();
            firstPage.Paragraphs.Add(new TextFragment("First Line"));

            // Add the second page and insert the second line of text
            Page secondPage = doc.Pages.Add();
            secondPage.Paragraphs.Add(new TextFragment("Second Line"));

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
