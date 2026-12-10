// Create a Two-Page PDF with Text using Aspose.Pdf
//
// Demonstrates how to create a PDF, add two pages, insert text on each page, and save the document
// using Aspose.Pdf.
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
        using (Document pdf = new Document())
        {
            // Add the required pages first – a freshly created Document has no pages.
            Page firstPage = pdf.Pages.Add();   // Page 1
            Page secondPage = pdf.Pages.Add();  // Page 2

            // Insert text on the first page
            TextFragment firstPageText = new TextFragment("First Page");
            firstPage.Paragraphs.Add(firstPageText);

            // Insert text on the second page
            TextFragment secondPageText = new TextFragment("Second Page");
            secondPage.Paragraphs.Add(secondPageText);

            // Save the PDF to the specified file
            pdf.Save("TwoPages.pdf");
        }

        Console.WriteLine("TwoPages.pdf has been created successfully.");
    }
}
