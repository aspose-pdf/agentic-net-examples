// Add Wrapped Paragraph to Specific PDF Page
//
// Demonstrates binding a PDF with PdfFileMend, enabling word‑wrap, and inserting a paragraph into
// page three within a defined rectangle, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string paragraphText = "This is a new paragraph added to page three.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF.
        var mend = new PdfFileMend();
        mend.BindPdf(inputPath);

        // Enable word‑wrap and set the wrap mode.
        mend.IsWordWrap = true;
        mend.WrapMode = WordWrapMode.ByWords;

        // Create a FormattedText instance (color, font style, encoding, embed flag, size).
        var formatted = new FormattedText(
            paragraphText,
            System.Drawing.Color.Black,                     // fully‑qualified System.Drawing.Color
            Aspose.Pdf.Facades.FontStyle.Helvetica,        // fully‑qualified FontStyle from Facades
            EncodingType.Winansi,
            false,
            12f);

        // Add the text to page 3 inside the rectangle (100,100)-(500,500).
        // Parameters: FormattedText, pageNumber, llx, lly, urx, ury.
        mend.AddText(formatted, 3, 100f, 100f, 500f, 500f);

        // Save the modified PDF and release resources.
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
