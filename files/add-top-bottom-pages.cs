using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample34.pdf";
        const string outputPath = "SampleTopBottomPages.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page (will be the last page in the collection)
            Page topPage = doc.Pages.Add();

            // Insert the text "Top" on the first added page
            TextFragment topFragment = new TextFragment("Top");
            topPage.Paragraphs.Add(topFragment);

            // Add the second new page
            Page bottomPage = doc.Pages.Add();

            // Insert the text "Bottom" on the second added page
            TextFragment bottomFragment = new TextFragment("Bottom");
            bottomPage.Paragraphs.Add(bottomFragment);

            // Save the updated document as a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF as '{outputPath}'.");
    }
}