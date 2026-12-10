// Add Intro and Conclusion Pages to PDF
//
// Demonstrates loading an existing PDF, adding new pages, inserting text fragments, and saving the
// result as a new file.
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
        const string inputPath = "InputY.pdf";
        const string outputPath = "IntroConclusion.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page (intro)
            Page introPage = doc.Pages.Add();

            // Insert introductory text onto the new page
            TextFragment introFragment = new TextFragment("Intro Text");
            introPage.Paragraphs.Add(introFragment);

            // Add the second new page (conclusion)
            Page conclusionPage = doc.Pages.Add();

            // Insert conclusion text onto the new page
            TextFragment conclusionFragment = new TextFragment("Conclusion Text");
            conclusionPage.Paragraphs.Add(conclusionFragment);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved file: {outputPath}");
    }
}