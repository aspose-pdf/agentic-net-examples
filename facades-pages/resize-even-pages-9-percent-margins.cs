// Resize Even Pages with 9% Margins in PDF
//
// Shows how to load a PDF, apply 9% margins to every even‑numbered page, and save the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // for MarginInfo

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document once – Document implements IDisposable
        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;

            // 9% margins expressed as a fraction of the page dimensions
            const double marginFraction = 0.09;

            for (int i = 1; i <= pageCount; i++)
            {
                // Apply resizing only to even‑numbered pages
                if (i % 2 == 0)
                {
                    Page page = doc.Pages[i];

                    // Calculate absolute margin values based on the current page size
                    double left   = page.PageInfo.Width  * marginFraction;
                    double right  = page.PageInfo.Width  * marginFraction;
                    double top    = page.PageInfo.Height * marginFraction;
                    double bottom = page.PageInfo.Height * marginFraction;

                    // Set the margins – this affects the layout of existing content when the page is re‑saved
                    page.PageInfo.Margin = new MarginInfo
                    {
                        Left   = left,
                        Right  = right,
                        Top    = top,
                        Bottom = bottom
                    };
                }
            }

            // Save the modified document to the desired output location
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
