// Add Two New Pages with Text to PDF
//
// Demonstrates opening an existing PDF, appending two new pages, inserting distinct text on each
// page, and saving the result as a new file using Aspose.Pdf.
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
        const string inputPath = "InputI.pdf";
        const string outputPath = "TwoNewPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF; using ensures proper disposal
        using (Document doc = new Document(inputPath))
        {
            // Add the first new page at the end of the document
            Page firstNewPage = doc.Pages.Add();

            // Insert the text "First New" on the first new page
            TextFragment tf1 = new TextFragment("First New");
            firstNewPage.Paragraphs.Add(tf1);

            // Add the second new page
            Page secondNewPage = doc.Pages.Add();

            // Insert the text "Second New" on the second new page
            TextFragment tf2 = new TextFragment("Second New");
            secondNewPage.Paragraphs.Add(tf2);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with two pages to '{outputPath}'.");
    }
}