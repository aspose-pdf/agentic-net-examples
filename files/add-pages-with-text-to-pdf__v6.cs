// Add Pages with Text to PDF
//
// Loads an existing PDF, adds two new pages, inserts the text "Page A" and "Page B" on them, and
// saves the updated document.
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
        const string inputPath = "Sample11.pdf";
        const string outputPath = "SampleABPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page and insert "Page A"
            Page pageA = doc.Pages.Add();
            TextFragment tfA = new TextFragment("Page A");
            pageA.Paragraphs.Add(tfA);

            // Add the second new page and insert "Page B"
            Page pageB = doc.Pages.Add();
            TextFragment tfB = new TextFragment("Page B");
            pageB.Paragraphs.Add(tfB);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with added pages to '{outputPath}'.");
    }
}