// Insert HTML Footer Table with Page Numbers into PDF
//
// Loads an existing PDF, creates an HTML fragment containing a table with a page number
// placeholder, replaces the placeholder for each page, and assigns the fragment as a footer on
// every page before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // HtmlFragment lives here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_footer.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // HTML fragment that will be used as a footer.
            // It contains a simple table with two cells.
            const string footerTemplate = @"
<table style='width:100%;border-collapse:collapse;'>
    <tr>
        <td style='border:1px solid #000;'>Page {pageNum}</td>
        <td style='border:1px solid #000; text-align:right;'>Confidential</td>
    </tr>
</table>";

            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Replace placeholder with the actual page number
                string footerHtml = footerTemplate.Replace("{pageNum}", i.ToString());

                // Create a HeaderFooter object (the correct type for page.Footer)
                HeaderFooter footer = new HeaderFooter();
                footer.Paragraphs.Add(new HtmlFragment(footerHtml));

                // Assign the HeaderFooter to the page's Footer property
                page.Footer = footer;
            }

            // Save the modified document (PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footers to '{outputPath}'.");
    }
}
