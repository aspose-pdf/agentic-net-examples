// Add Footer to PDF Using PdfFileMend and FormattedText
//
// Demonstrates how to bind an existing PDF, create a multi‑line footer with FormattedText, and
// apply it to every page using PdfFileMend before saving the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf.Facades;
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

        // Get total page count via PdfFileInfo
        int totalPages;
        using (var info = new PdfFileInfo(inputPath))
        {
            totalPages = info.NumberOfPages;
        }

        // Build the multi‑line footer using FormattedText.
        var footer = new FormattedText(
            "Prepared by",                     // first line
            Color.Black,                       // text colour (System.Drawing.Color)
            "Arial",                          // font name
            EncodingType.Winansi,
            false,                             // embed flag
            12f);                              // font size
        footer.AddNewLineText("John Doe");   // second line

        const float bottomMargin = 15f; // points from the bottom of the page
        const float leftX = 0f;         // left‑aligned X position
        const float rightX = 500f;      // a wide enough right bound (actual width is not required)
        const float topY = bottomMargin + 15f; // a small height for the footer rectangle

        // Use PdfFileMend to add the formatted text to every page.
        using (var mend = new PdfFileMend())
        {
            mend.BindPdf(inputPath);

            // Build an array with all page numbers (1‑based).
            int[] pages = new int[totalPages];
            for (int i = 0; i < totalPages; i++)
                pages[i] = i + 1;

            // Add the footer to the specified rectangle on each page.
            // Overload: AddText(FormattedText, int[] pages, float llx, float lly, float urx, float ury)
            mend.AddText(footer, pages, leftX, bottomMargin, rightX, topY);

            mend.Save(outputPath);
            mend.Close();
        }

        Console.WriteLine($"Footer added and saved to '{outputPath}'.");
    }
}
