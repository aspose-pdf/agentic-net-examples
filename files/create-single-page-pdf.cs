using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "SinglePage.pdf";

        // Create a new PDF document; the using block ensures deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page first – a freshly created Document does not contain any pages.
            Page page = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment text = new TextFragment("Single Page Text");

            // Add the text fragment to the page's paragraph collection
            page.Paragraphs.Add(text);

            // Save the document as a PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
