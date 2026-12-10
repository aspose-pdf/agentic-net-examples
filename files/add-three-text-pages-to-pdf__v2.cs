using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample36.pdf";
        const string outputPath = "SampleThreePagesText.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add first new page with text
            Page page1 = doc.Pages.Add();
            TextFragment tf1 = new TextFragment("Page One");
            page1.Paragraphs.Add(tf1);

            // Add second new page with text
            Page page2 = doc.Pages.Add();
            TextFragment tf2 = new TextFragment("Page Two");
            page2.Paragraphs.Add(tf2);

            // Add third new page with text
            Page page3 = doc.Pages.Add();
            TextFragment tf3 = new TextFragment("Page Three");
            page3.Paragraphs.Add(tf3);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with three pages to '{outputPath}'.");
    }
}