// Add Bold Page Numbers to PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, add a bold page number as a
// TextFragment positioned at the bottom‑right, and save the modified document.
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
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a TextFragment containing the page number
                TextFragment tf = new TextFragment(i.ToString());

                // Apply bold style to the text
                tf.TextState.FontStyle = FontStyles.Bold;

                // Optional: set a readable font and size
                tf.TextState.Font = FontRepository.FindFont("Arial");
                tf.TextState.FontSize = 12;

                // Position the page number (example: bottom‑right corner)
                tf.Position = new Position(page.PageInfo.Width - 50, 20);

                // Add the fragment to the page's paragraph collection
                page.Paragraphs.Add(tf);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added and saved to '{outputPath}'.");
    }
}