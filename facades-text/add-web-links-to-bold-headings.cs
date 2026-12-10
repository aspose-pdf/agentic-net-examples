// Add Web Links to Bold Headings in PDF
//
// Loads a PDF, extracts bold text fragments (headings) using TextFragmentAbsorber, creates
// clickable web link annotations for each heading with PdfContentEditor.CreateWebLink, and saves
// the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // System.Drawing.Rectangle is required by CreateWebLink
using Aspose.Pdf;
using Aspose.Pdf.Text; // for FontStyles enum
using Aspose.Pdf.Facades;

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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Use TextFragmentAbsorber to get access to TextFragments collection
            TextFragmentAbsorber absorber = new TextFragmentAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            doc.Pages.Accept(absorber);

            // Prepare the content editor for adding web links
            using (PdfContentEditor editor = new PdfContentEditor())
            {
                editor.BindPdf(doc);

                // Iterate over each extracted fragment
                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // Identify bold headings – check the FontStyle flag for Bold
                    if (fragment.TextState != null &&
                        (fragment.TextState.FontStyle & FontStyles.Bold) == FontStyles.Bold)
                    {
                        // Page number (1‑based)
                        int pageNumber = fragment.Page.Number;

                        // PDF rectangle of the fragment (Aspose.Pdf.Rectangle)
                        Aspose.Pdf.Rectangle pdfRect = fragment.Rectangle;

                        // Convert to System.Drawing.Rectangle required by CreateWebLink
                        int x = (int)pdfRect.LLX;
                        int y = (int)pdfRect.LLY;
                        int width = (int)(pdfRect.URX - pdfRect.LLX);
                        int height = (int)(pdfRect.URY - pdfRect.LLY);
                        System.Drawing.Rectangle drawRect = new System.Drawing.Rectangle(x, y, width, height);

                        // Build a simple URL based on the heading text (URL‑encode spaces)
                        string url = "https://example.com/search?q=" + Uri.EscapeDataString(fragment.Text.Trim());

                        // Create the web link annotation on the specified page
                        editor.CreateWebLink(drawRect, url, pageNumber);
                    }
                }

                // Save the modified document
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF with web links saved to '{outputPath}'.");
    }
}
