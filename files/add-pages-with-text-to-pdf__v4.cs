// Add Pages with Text to PDF
//
// Shows how to open an existing PDF, add two new pages, insert a line of text on each page, and
// save the result as a new PDF file.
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
        const string inputPath = "InputV.pdf";
        const string outputPath = "TwoLines.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page
            Page firstPage = doc.Pages.Add();
            // Insert "First Line" on the first new page
            TextFragment firstLine = new TextFragment("First Line");
            firstPage.Paragraphs.Add(firstLine);

            // Add the second new page
            Page secondPage = doc.Pages.Add();
            // Insert "Second Line" on the second new page
            TextFragment secondLine = new TextFragment("Second Line");
            secondPage.Paragraphs.Add(secondLine);

            // Save the modified PDF as TwoLines.pdf
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}