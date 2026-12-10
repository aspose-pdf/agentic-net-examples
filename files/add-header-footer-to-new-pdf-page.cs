using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "InputR.pdf";
        const string outputPath = "HeaderFooterSamePage.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // ----- Insert Header -----
            // Create a text fragment for the header
            TextFragment header = new TextFragment("Header");
            // Position near the top of the page (50 points from left, 50 points from top)
            // Page height is obtained from PageInfo.Height
            header.Position = new Position(50, newPage.PageInfo.Height - 50);
            // Add the header fragment to the page's paragraph collection
            newPage.Paragraphs.Add(header);

            // ----- Insert Footer -----
            // Create a text fragment for the footer
            TextFragment footer = new TextFragment("Footer");
            // Position near the bottom of the page (50 points from left, 50 points from bottom)
            footer.Position = new Position(50, 50);
            // Add the footer fragment to the page's paragraph collection
            newPage.Paragraphs.Add(footer);

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}