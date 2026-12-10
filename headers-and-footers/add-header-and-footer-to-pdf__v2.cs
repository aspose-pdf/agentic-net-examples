// Add Header and Footer to PDF Pages
//
// Demonstrates loading a PDF, creating a custom text header and footer, applying them to every
// page, updating pagination placeholders, and saving the modified document.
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
        const string outputPath = "output_with_header_footer.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ----- Create header -----
            HeaderFooter header = new HeaderFooter();
            TextFragment headerFragment = new TextFragment("Document Header");
            headerFragment.TextState.FontSize = 12;
            headerFragment.TextState.Font = FontRepository.FindFont("Arial");
            // Add the fragment to the header's paragraph collection
            header.Paragraphs.Add(headerFragment);

            // ----- Create footer -----
            HeaderFooter footer = new HeaderFooter();
            TextFragment footerFragment = new TextFragment("Page Footer - Confidential");
            footerFragment.TextState.FontSize = 10;
            footerFragment.TextState.Font = FontRepository.FindFont("Arial");
            // Add the fragment to the footer's paragraph collection
            footer.Paragraphs.Add(footerFragment);

            // Assign header and footer to every page in the document
            foreach (Page page in doc.Pages)
            {
                page.Header = header;
                page.Footer = footer;
            }

            // If you use pagination placeholders like $p and $P, update them now
            doc.Pages.UpdatePagination();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with header and footer to '{outputPath}'.");
    }
}
