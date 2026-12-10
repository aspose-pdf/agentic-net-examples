using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "InputW.pdf";
        const string outputPath = "CountDisplay.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---- Add first page with the text "Sample" ----
            Page samplePage = doc.Pages.Add();                     // Adds a new blank page
            TextFragment sampleText = new TextFragment("Sample"); // Create text fragment
            samplePage.Paragraphs.Add(sampleText);                // Insert fragment into page

            // ---- Retrieve current page count ----
            int pageCount = doc.Pages.Count; // Aspose.Pdf uses 1‑based indexing; Count returns total pages

            // ---- Add second page displaying the page count ----
            Page countPage = doc.Pages.Add();
            TextFragment countText = new TextFragment($"Page count: {pageCount}");
            countPage.Paragraphs.Add(countText);

            // ---- Save the modified document as PDF ----
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}