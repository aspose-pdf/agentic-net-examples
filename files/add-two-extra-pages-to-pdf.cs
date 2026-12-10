// Add Two Extra Pages with Text to PDF
//
// Demonstrates loading an existing PDF, appending two new pages, inserting text on each page, and
// saving the result as a new file.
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
        const string inputPath = "InputD.pdf";
        const string outputPath = "TwoExtras.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first extra page and insert text
            Page extraPage1 = doc.Pages.Add();
            TextFragment tf1 = new TextFragment("Extra Page");
            extraPage1.Paragraphs.Add(tf1);

            // Add the second extra page and insert text
            Page extraPage2 = doc.Pages.Add();
            TextFragment tf2 = new TextFragment("Second Extra");
            extraPage2.Paragraphs.Add(tf2);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved to '{outputPath}'.");
    }
}