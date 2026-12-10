// Add Web Links to Bold Section Titles in PDF
//
// Loads a PDF, extracts bold text fragments, creates web‑link annotations over those fragments, and
// saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using System.Drawing; // Needed for System.Drawing.Rectangle used by PdfContentEditor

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
            // Create a PdfContentEditor and bind it to the document
            PdfContentEditor editor = new PdfContentEditor();
            editor.BindPdf(doc);

            // Iterate through all pages (Aspose.Pdf uses 1‑based indexing)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Use TextFragmentAbsorber to obtain individual text fragments
                TextFragmentAbsorber absorber = new TextFragmentAbsorber();
                absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
                page.Accept(absorber);

                foreach (TextFragment fragment in absorber.TextFragments)
                {
                    // Identify bold section titles (check FontStyle flag)
                    if ((fragment.TextState.FontStyle & FontStyles.Bold) != 0)
                    {
                        // Convert Aspose.Pdf.Rectangle to System.Drawing.Rectangle
                        Aspose.Pdf.Rectangle aspRect = fragment.Rectangle;
                        int rectX = (int)aspRect.LLX;
                        int rectY = (int)aspRect.LLY;
                        int rectWidth = (int)(aspRect.URX - aspRect.LLX);
                        int rectHeight = (int)(aspRect.URY - aspRect.LLY);
                        System.Drawing.Rectangle linkRect = new System.Drawing.Rectangle(rectX, rectY, rectWidth, rectHeight);

                        // Example URL – you can customize as needed
                        string url = "https://example.com";

                        // Create the web link on the current page
                        // Overload: CreateWebLink(System.Drawing.Rectangle rect, string url, int pageNumber)
                        editor.CreateWebLink(linkRect, url, fragment.Page.Number);
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with web links saved to '{outputPath}'.");
    }
}
