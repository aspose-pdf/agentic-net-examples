// Add HTML Header and Footer to PDF
//
// Demonstrates loading a PDF, creating header and footer using HTML fragments, applying them to
// every page, updating pagination placeholders, and saving the modified document.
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

        // HTML fragments for header and footer
        string headerHtml = "<div style='font-size:12pt; color:gray; text-align:center;'>Document Header</div>";
        string footerHtml = "<div style='font-size:12pt; color:gray; text-align:center;'>Page <page-number/> of <page-count/></div>";

        // Load the PDF document using the core Document API
        Document pdfDoc = new Document(inputPath);

        // Create header Footer objects using core HeaderFooter class
        HeaderFooter header = new HeaderFooter();
        header.Paragraphs.Add(new HtmlFragment(headerHtml));

        HeaderFooter footer = new HeaderFooter();
        footer.Paragraphs.Add(new HtmlFragment(footerHtml));

        // Assign header and footer to every page
        foreach (Page page in pdfDoc.Pages)
        {
            page.Header = header;
            page.Footer = footer;
        }

        // Update pagination placeholders (e.g., $p, $P) if they are used inside the fragments
        pdfDoc.Pages.UpdatePagination();

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"PDF saved with header and footer to '{outputPath}'.");
    }
}
