// Add Content Page and Display Page Count in PDF
//
// Demonstrates loading an existing PDF, adding a page with custom text, retrieving the total page
// count, adding another page that shows this count, and saving the result as a new file.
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
        const string inputPath  = "Sample35.pdf";
        const string outputPath = "SampleContentCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // --- Add a new page with the text "Content" ---
            Page contentPage = doc.Pages.Add();                     // 1‑based indexing, new page is the last one
            TextFragment contentFragment = new TextFragment("Content");
            contentPage.Paragraphs.Add(contentFragment);

            // Retrieve the current page count (includes the page just added)
            int pageCount = doc.Pages.Count;

            // --- Add another page that displays the page count ---
            Page countPage = doc.Pages.Add();
            TextFragment countFragment = new TextFragment($"Page count: {pageCount}");
            countPage.Paragraphs.Add(countFragment);

            // Save the modified document as a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}