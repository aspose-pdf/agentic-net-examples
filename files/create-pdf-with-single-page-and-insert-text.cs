using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "StandaloneInsert.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Insert the desired text onto the page
            TextFragment text = new TextFragment("Standalone Insert");
            page.Paragraphs.Add(text);

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}