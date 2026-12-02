using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "Sample32.pdf";
        const string outputPath = "SampleAlphaBetaGamma.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Text strings to add on new pages
            string[] texts = { "Alpha", "Beta", "Gamma" };

            foreach (string txt in texts)
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired content
                TextFragment fragment = new TextFragment(txt);

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(fragment);
            }

            // Save the modified document to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}