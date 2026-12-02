using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample9.pdf";
        const string outputPath = "SampleTwoPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first new page and insert text
            Page firstNewPage = doc.Pages.Add();
            firstNewPage.Paragraphs.Add(new TextFragment("New Page"));

            // Add second new page and insert text
            Page secondNewPage = doc.Pages.Add();
            secondNewPage.Paragraphs.Add(new TextFragment("Another Page"));

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}