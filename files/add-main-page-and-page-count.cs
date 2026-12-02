using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample39.pdf";
        const string outputPath = "SampleMainCount.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF
        using (Document doc = new Document(inputPath))
        {
            // Add a new page with the text "Main"
            Page mainPage = doc.Pages.Add();
            mainPage.Paragraphs.Add(new TextFragment("Main"));

            // Retrieve the current page count (after adding the first page)
            int pageCount = doc.Pages.Count;

            // Add another page that shows the page count
            Page countPage = doc.Pages.Add();
            countPage.Paragraphs.Add(new TextFragment($"Page count: {pageCount}"));

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}