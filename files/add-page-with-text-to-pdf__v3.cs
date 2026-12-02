using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample1.pdf";
        const string outputPath = "SampleAdded.pdf";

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
            TextFragment fragment = new TextFragment("Added Sample");

            // Add the text fragment to the page's paragraph collection
            newPage.Paragraphs.Add(fragment);

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}