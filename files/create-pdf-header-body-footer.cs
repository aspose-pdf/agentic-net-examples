// Create PDF with Header, Body, and Footer Pages
//
// Demonstrates how to generate a PDF, add three pages, and place distinct text fragments (Header,
// Body, Footer) on each page using Aspose.Pdf.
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
        const string outputPath = "HeaderBodyFooter.pdf";

        // Create a new PDF document with deterministic disposal
        using (Document doc = new Document())
        {
            // Add three pages (Aspose.Pdf uses 1‑based indexing)
            Page page1 = doc.Pages.Add();
            Page page2 = doc.Pages.Add();
            Page page3 = doc.Pages.Add();

            // Insert "Header" on the first page
            TextFragment header = new TextFragment("Header");
            header.TextState.FontSize = 24;
            header.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            page1.Paragraphs.Add(header);

            // Insert "Body" on the second page
            TextFragment body = new TextFragment("Body");
            body.TextState.FontSize = 18;
            body.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            page2.Paragraphs.Add(body);

            // Insert "Footer" on the third page
            TextFragment footer = new TextFragment("Footer");
            footer.TextState.FontSize = 24;
            footer.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            page3.Paragraphs.Add(footer);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}