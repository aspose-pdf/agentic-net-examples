// Add Insert Page and Display Page Count in PDF
//
// Demonstrates opening an existing PDF, adding a page with custom text, retrieving the total page
// count, adding another page that shows this count, and saving the modified document.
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
        const string inputPath  = "Sample25.pdf";
        const string outputPath = "SampleSingleInsertCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new page and place the word "Insert" on it
            Page insertPage = doc.Pages.Add();
            TextFragment insertText = new TextFragment("Insert");
            insertPage.Paragraphs.Add(insertText);

            // Retrieve the current page count (includes the newly added page)
            int pageCount = doc.Pages.Count;

            // Add another page that displays the page count
            Page countPage = doc.Pages.Add();
            TextFragment countText = new TextFragment($"Page count: {pageCount}");
            countPage.Paragraphs.Add(countText);

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}