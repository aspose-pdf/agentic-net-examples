// Add Pages with Text to PDF
//
// Demonstrates opening an existing PDF, adding two new pages, inserting text on each page, and
// saving the modified document.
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
        const string inputPath  = "InputC.pdf";
        const string outputPath = "AddedPagesInputC.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add first new page at the end of the document
            Page firstPage = doc.Pages.Add();
            // Insert text "First Added" on the new page
            TextFragment tf1 = new TextFragment("First Added")
            {
                // Example styling (optional)
                TextState = { FontSize = 14, ForegroundColor = Aspose.Pdf.Color.Black }
            };
            firstPage.Paragraphs.Add(tf1);

            // Add second new page
            Page secondPage = doc.Pages.Add();
            // Insert text "Second Added" on the second new page
            TextFragment tf2 = new TextFragment("Second Added")
            {
                TextState = { FontSize = 14, ForegroundColor = Aspose.Pdf.Color.Black }
            };
            secondPage.Paragraphs.Add(tf2);

            // Save the modified PDF to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with added pages to '{outputPath}'.");
    }
}