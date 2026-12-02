using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample20.pdf";
        const string outputPath = "SampleIntroCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // -------------------------------------------------
            // 1. Add a new page with the text "Intro"
            // -------------------------------------------------
            Page introPage = doc.Pages.Add(); // adds at the end
            TextFragment introText = new TextFragment("Intro");
            introPage.Paragraphs.Add(introText);

            // -------------------------------------------------
            // 2. Retrieve the current page count (including the Intro page)
            // -------------------------------------------------
            int pageCount = doc.Pages.Count; // 1‑based indexing, Count is total pages

            // -------------------------------------------------
            // 3. Add another page that displays the page count
            // -------------------------------------------------
            Page countPage = doc.Pages.Add();
            TextFragment countText = new TextFragment($"Page count: {pageCount}");
            countPage.Paragraphs.Add(countText);

            // -------------------------------------------------
            // 4. Save the modified document as SampleIntroCount.pdf
            // -------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}