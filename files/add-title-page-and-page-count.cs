// Add Title Page and Page Count to PDF
//
// Demonstrates opening an existing PDF, adding a page with a title, retrieving the total page
// count, adding another page that displays the count, and saving the result as a new file.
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
        const string inputPath = "Sample56.pdf";
        const string outputPath = "SampleTitleCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new page at the end and place the title text on it
            Page titlePage = doc.Pages.Add();
            titlePage.Paragraphs.Add(new TextFragment("Title"));

            // Retrieve the current page count (includes the title page just added)
            int pageCount = doc.Pages.Count;

            // Add another page and display the page count
            Page countPage = doc.Pages.Add();
            countPage.Paragraphs.Add(new TextFragment($"Page count: {pageCount}"));

            // Save the modified document as a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved output to '{outputPath}'.");
    }
}