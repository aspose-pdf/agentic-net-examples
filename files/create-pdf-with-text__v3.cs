// Create PDF with Text Using Aspose.Pdf
//
// Shows how to create a PDF document, add a page, insert a text fragment, and save the file using
// Aspose.Pdf in C#.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page (Aspose.Pdf uses 1‑based page indexing)
            doc.Pages.Add();

            // Get the first (and only) page
            Page page = doc.Pages[1];

            // Insert the desired text into the page
            TextFragment tf = new TextFragment("Lorem Ipsum Dolor");
            page.Paragraphs.Add(tf);

            // Save the PDF to the specified file name
            doc.Save("LoremDolor.pdf");
        }

        Console.WriteLine("PDF created and saved as LoremDolor.pdf");
    }
}