// Resize PDF Pages Content to 80% Width and 90% Height
//
// Shows how to load a PDF, calculate margin values and use Aspose.Pdf.Facades.PdfFileEditor to
// resize the contents of all pages to 80% of the original width and 90% of the original height.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output4.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document using Aspose.Pdf.Document
            Document doc = new Document(inputPath);

            // Determine all page numbers (1‑based indexing)
            int[] pages = Enumerable.Range(1, doc.Pages.Count).ToArray();

            // Desired scaling factors
            const double widthScale = 0.8;   // 80% of original width
            const double heightScale = 0.9;  // 90% of original height

            // Compute margins that achieve the required scaling for the first page size.
            // The same margins are applied to all pages – this works for uniformly sized pages.
            double pageWidth = doc.Pages[1].PageInfo.Width;
            double pageHeight = doc.Pages[1].PageInfo.Height;

            double horizontalMargin = (1 - widthScale) * pageWidth / 2.0; // left + right total margin
            double verticalMargin   = (1 - heightScale) * pageHeight / 2.0; // top + bottom total margin

            // Create resize parameters using the Margins factory method.
            var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(
                horizontalMargin, // left
                horizontalMargin, // right
                verticalMargin,   // top
                verticalMargin    // bottom
            );

            // Perform the resize operation.
            PdfFileEditor editor = new PdfFileEditor();
            editor.ResizeContents(doc, pages, resizeParams);

            // Save the modified document.
            doc.Save(outputPath);

            Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
