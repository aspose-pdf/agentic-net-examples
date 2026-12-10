using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample4.pdf";
        const string outputPath = "SampleCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new page and place the text "Content" on it
            Page contentPage = doc.Pages.Add();
            TextFragment contentFragment = new TextFragment("Content");
            contentPage.Paragraphs.Add(contentFragment);

            // Retrieve the current page count (includes the newly added page)
            int pageCount = doc.Pages.Count;

            // Add another page that displays the page count
            Page countPage = doc.Pages.Add();
            TextFragment countFragment = new TextFragment($"Page count: {pageCount}");
            countPage.Paragraphs.Add(countFragment);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}