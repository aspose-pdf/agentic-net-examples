// Add HTML Footer with Document Title to PDF Pages
//
// Demonstrates loading a PDF, extracting its title (or filename), creating an HTML footer fragment,
// applying it to every page, and saving the updated document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the document title; fall back to file name if not set
            string title = doc.Info.Title;
            if (string.IsNullOrEmpty(title))
                title = Path.GetFileNameWithoutExtension(inputPath);

            // Build a simple HTML fragment that will be used as the footer
            string htmlFooter = $"<div style='text-align:center; font-size:10pt;'>{title}</div>";

            // Create a HeaderFooter object and add the HTML fragment to it
            HeaderFooter footer = new HeaderFooter();
            footer.Paragraphs.Add(new HtmlFragment(htmlFooter));

            // Assign the same footer to every page
            foreach (Page page in doc.Pages)
            {
                page.Footer = footer;
            }

            // Update pagination placeholders if any (optional for static footer)
            doc.Pages.UpdatePagination();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with HTML footers to '{outputPath}'.");
    }
}
