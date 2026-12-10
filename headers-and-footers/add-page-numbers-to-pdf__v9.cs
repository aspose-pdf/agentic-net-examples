// Add Page Numbers to PDF Using Aspose.Pdf
//
// Demonstrates loading a PDF, iterating through its pages, adding a page number as a TextFragment
// with Arial 16pt font, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the Arial font (fallback to default if not found)
            Font arial = FontRepository.FindFont("Arial");

            // Pages are 1‑based; iterate through each page
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a text fragment containing the page number
                TextFragment tf = new TextFragment(i.ToString());

                // Apply the required font and size
                tf.TextState.Font = arial;
                tf.TextState.FontSize = 16;

                // Position the page number (example: bottom‑right corner)
                tf.Position = new Position(500, 20); // adjust coordinates as needed

                // Add the fragment to the page's paragraph collection
                page.Paragraphs.Add(tf);
            }

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added and saved to '{outputPath}'.");
    }
}