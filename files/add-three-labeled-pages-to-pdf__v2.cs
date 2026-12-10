// Add Three Labeled Pages to PDF
//
// Shows how to load an existing PDF, append three new pages, place centered text labels on each
// page, and save the modified document.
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
        const string inputPath = "InputX.pdf";
        const string outputPath = "ABCPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Append three new pages at the end of the document
            Page pageA = doc.Pages.Add();
            Page pageB = doc.Pages.Add();
            Page pageC = doc.Pages.Add();

            // Local function to place a text fragment on a page
            void AddText(Page page, string text)
            {
                TextFragment tf = new TextFragment(text);
                tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black; // cross‑platform color
                tf.TextState.FontSize = 24;
                tf.TextState.Font = FontRepository.FindFont("Arial");
                // Position the text roughly at the centre of the page
                tf.Position = new Position(page.PageInfo.Width / 2, page.PageInfo.Height / 2);
                page.Paragraphs.Add(tf);
            }

            // Insert the required labels on each new page
            AddText(pageA, "Page A");
            AddText(pageB, "Page B");
            AddText(pageC, "Page C");

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved new PDF with added pages to '{outputPath}'.");
    }
}