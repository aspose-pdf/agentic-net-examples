// Add HTML Header to All PDF Pages
//
// Demonstrates loading an existing PDF, creating an HtmlFragment with a styled paragraph, inserting
// it as a header on every page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;   // for text styling if needed

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Define an HTML fragment containing a styled paragraph.
            // Inline CSS is used to set font size, color, and margin.
            string html = @"<p style='font-size:14pt; color:#2A7AE2; margin:0;'>
                                This is a header added to each page.
                            </p>";

            // Create the HtmlFragment object.
            HtmlFragment headerFragment = new HtmlFragment(html);

            // Add the fragment to every page in the document.
            // Aspose.Pdf uses 1‑based page indexing.
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // Insert the fragment at the top of the page's paragraphs collection.
                page.Paragraphs.Insert(0, headerFragment);
            }

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with HTML header fragments to '{outputPath}'.");
    }
}