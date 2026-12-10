// Add Header and Page Count to PDF
//
// Shows how to load an existing PDF, add a page with a header, retrieve the total page count, add
// another page displaying that count, and save the modified document.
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
        const string inputPath  = "Sample31.pdf";
        const string outputPath = "SampleHeaderCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Add a new page and place the header text.
            Page headerPage = doc.Pages.Add();
            headerPage.Paragraphs.Add(new TextFragment("Header"));

            // Retrieve the current page count (includes the newly added header page).
            int pageCount = doc.Pages.Count;

            // Add another page that displays the page count.
            Page countPage = doc.Pages.Add();
            countPage.Paragraphs.Add(new TextFragment($"Page count: {pageCount}"));

            // Save the modified document as a new PDF file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}