// Insert Pages and Display Page Count in PDF
//
// Demonstrates loading an existing PDF, adding a page with custom text, retrieving the total page
// count, adding another page that shows this count, and saving the result.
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
        const string inputPath  = "InputK.pdf";
        const string outputPath = "CountAndInsert.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -------------------------------------------------
            // 1. Add a new page with the text "Insert"
            // -------------------------------------------------
            Page insertPage = doc.Pages.Add();
            TextFragment insertText = new TextFragment("Insert")
            {
                // Use Aspose.Pdf.Color for cross‑platform compatibility
                TextState = { ForegroundColor = Aspose.Pdf.Color.Black }
            };
            insertPage.Paragraphs.Add(insertText);

            // -------------------------------------------------
            // 2. Retrieve the current page count (after insertion)
            // -------------------------------------------------
            int pageCount = doc.Pages.Count; // Pages are 1‑based; Count reflects total pages

            // -------------------------------------------------
            // 3. Add another page that displays the page count
            // -------------------------------------------------
            Page countPage = doc.Pages.Add();
            TextFragment countText = new TextFragment($"Page count: {pageCount}")
            {
                TextState = { ForegroundColor = Aspose.Pdf.Color.Black }
            };
            countPage.Paragraphs.Add(countText);

            // -------------------------------------------------
            // 4. Save the modified document as CountAndInsert.pdf
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}