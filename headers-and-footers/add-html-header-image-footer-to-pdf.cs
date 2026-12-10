// Add HTML Header and Image Footer to PDF
//
// Demonstrates loading a PDF, inserting an HTML header on each page and adding an image stamp as a
// footer, then saving the modified document.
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
        const string footerImagePath = "footer.png"; // image to use as footer

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(footerImagePath))
        {
            Console.Error.WriteLine($"Footer image not found: {footerImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Prepare the HTML header fragment (will be cloned per page)
            string headerHtml = "<h1 style=\"text-align:center;\">Document Header</h1>";

            // Apply the header to every page
            foreach (Page page in doc.Pages)
            {
                // Create a fresh HtmlFragment for each page (a fragment can belong to only one page at a time)
                HtmlFragment headerFragment = new HtmlFragment(headerHtml)
                {
                    // Optional: give a small top margin so the header does not touch the page edge
                    Margin = new MarginInfo { Top = 10 }
                };
                page.Paragraphs.Add(headerFragment);
            }

            // Prepare an image stamp to act as a footer
            ImageStamp footerStamp = new ImageStamp(footerImagePath)
            {
                // Position the stamp at the bottom centre of the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Bottom,
                // Ensure the stamp does not overlap page content
                Background = false,
                // Opacity (1.0 = fully opaque)
                Opacity = 1.0
            };

            // Apply the image footer to every page
            foreach (Page page in doc.Pages)
            {
                page.AddStamp(footerStamp);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
