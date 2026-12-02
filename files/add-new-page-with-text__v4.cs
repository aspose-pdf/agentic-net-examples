using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "Sample43.pdf";
        const string outputPath = "SampleContentOnly.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment containing the desired content
            TextFragment tf = new TextFragment("Content");

            // Add the text fragment to the new page
            newPage.Paragraphs.Add(tf);

            // Save the modified document as a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with added page to '{outputPath}'.");
    }
}