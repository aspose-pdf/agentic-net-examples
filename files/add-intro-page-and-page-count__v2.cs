// Add Intro Page and Display Page Count in PDF
//
// Demonstrates opening an existing PDF, adding a new page with the text "Intro", retrieving the
// total page count, adding another page that shows this count, and saving the result.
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
        const string inputPath  = "Sample60.pdf";
        const string outputPath = "SampleIntroCount2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -------------------------------------------------
            // 1. Add a new page at the end of the document
            // -------------------------------------------------
            Page introPage = doc.Pages.Add();

            // Insert the text "Intro" onto the new page
            TextFragment introText = new TextFragment("Intro");
            introPage.Paragraphs.Add(introText);

            // -------------------------------------------------
            // 2. Retrieve the current page count (after adding the intro page)
            // -------------------------------------------------
            int pageCount = doc.Pages.Count; // 1‑based indexing, Count reflects total pages

            // -------------------------------------------------
            // 3. Add another page that displays the page count
            // -------------------------------------------------
            Page countPage = doc.Pages.Add();

            // Create a text fragment showing the count
            TextFragment countText = new TextFragment($"Page count: {pageCount}");
            countPage.Paragraphs.Add(countText);

            // -------------------------------------------------
            // 4. Save the modified PDF to the specified output file
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}