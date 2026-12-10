// Add HTML Footer and Centered Page Numbers to PDF
//
// Loads a PDF, adds an HTML footer to each page and a centered page number stamp, then saves the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // HtmlFragment, TextState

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

        using (Document doc = new Document(inputPath))
        {
            // ---------- HTML Footer ----------
            HeaderFooter htmlFooter = new HeaderFooter();

            HtmlFragment footerFragment = new HtmlFragment(
                "<div style='font-size:10pt; text-align:center;'>Confidential Document</div>");
            htmlFooter.Paragraphs.Add(footerFragment);

            foreach (Page page in doc.Pages)
            {
                page.Footer = htmlFooter;
            }

            // Update pagination placeholders (optional when using $p/$P placeholders)
            doc.Pages.UpdatePagination();

            // ---------- Centered Page Number Stamp ----------
            PageNumberStamp pageNumberStamp = new PageNumberStamp();
            pageNumberStamp.HorizontalAlignment = HorizontalAlignment.Center;
            pageNumberStamp.VerticalAlignment   = VerticalAlignment.Bottom;
            pageNumberStamp.BottomMargin        = 20;
            pageNumberStamp.StartingNumber      = 1;
            // Configure TextState via the read‑only TextState property
            pageNumberStamp.TextState.FontSize = 12;
            pageNumberStamp.TextState.ForegroundColor = Color.Black;

            foreach (Page page in doc.Pages)
            {
                page.AddStamp(pageNumberStamp);
            }

            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with HTML footer and page numbers to '{outputPath}'.");
    }
}
