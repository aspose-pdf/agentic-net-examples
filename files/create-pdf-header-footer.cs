using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "HeaderFooterPDF.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add the first page (pages are 1‑based)
            Page page1 = doc.Pages.Add();

            // Insert "Header" text on the first page
            TextFragment header = new TextFragment("Header");
            page1.Paragraphs.Add(header);

            // Add the second page
            Page page2 = doc.Pages.Add();

            // Insert "Footer" text on the second page
            TextFragment footer = new TextFragment("Footer");
            page2.Paragraphs.Add(footer);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}