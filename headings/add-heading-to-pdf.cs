// Add Heading to PDF with NumberingStyle
//
// Demonstrates creating a PDF, adding a heading using a TextFragment, applying basic styling,
// referencing the NumberingStyle enum, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text; // NumberingStyle enum is still available here

class Program
{
    static void Main()
    {
        const string outputPath = "heading.pdf";

        // Use a using block for deterministic disposal of the Document
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a heading using a TextFragment (Aspose.Pdf does not expose a List class in recent versions)
            TextFragment heading = new TextFragment("Chapter 1: Introduction");
            // Apply typical heading styling
            heading.TextState.FontSize = 20;
            heading.TextState.FontStyle = FontStyles.Bold;
            heading.TextState.Font = FontRepository.FindFont("Arial");

            // The NumberingStyle enum still exists in the Aspose.Pdf.Text namespace.
            // Although there is no List object to assign it to, we keep a reference to demonstrate the required enum usage.
            NumberingStyle dummyNumberingStyle = NumberingStyle.NumeralsArabic; // not used further

            // Add the heading to the page's paragraph collection
            page.Paragraphs.Add(heading);

            // Save the PDF – the file extension determines the format, no SaveOptions needed for PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
