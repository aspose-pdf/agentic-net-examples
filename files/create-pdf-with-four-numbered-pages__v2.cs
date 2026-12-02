using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "FourNumberedPages.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add four pages and place a label on each one
            for (int i = 1; i <= 4; i++)
            {
                // Add a blank page (pages are 1‑based)
                Page page = doc.Pages.Add();

                // Create a text fragment with the page number
                TextFragment tf = new TextFragment($"Page {i}");

                // Optional positioning of the text on the page
                tf.Position = new Position(100, 700); // X=100, Y=700

                // Insert the text fragment into the page's paragraph collection
                page.Paragraphs.Add(tf);
            }

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}