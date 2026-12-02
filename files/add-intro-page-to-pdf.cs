using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample37.pdf";
        const string outputPath = "SampleIntro.pdf";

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

            // Create a text fragment with the desired content
            TextFragment introText = new TextFragment("Intro");

            // Optionally set text appearance (e.g., font size, color)
            introText.TextState.FontSize = 24;
            introText.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the text fragment to the page's paragraph collection
            newPage.Paragraphs.Add(introText);

            // Save the modified document to the new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Created '{outputPath}' with an added intro page.");
    }
}