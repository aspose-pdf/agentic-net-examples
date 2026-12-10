// Add Formatted Text to PDF Page with PdfFileMend
//
// Binds an existing PDF, creates a FormattedText object, and adds the text "Underline Example" to
// page 6 at specified coordinates, then saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf.Facades; // FormattedText, EncodingType, PdfFileMend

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

        try
        {
            // 1. Bind the source PDF to PdfFileMend
            PdfFileMend mend = new PdfFileMend();
            mend.BindPdf(inputPath);

            // 2. Define the page(s) that will receive the text – page numbers are 1‑based
            int[] targetPages = new[] { 6 };

            // 3. Define the rectangle where the text will be placed (float values)
            float lowerLeftX = 300f;
            float lowerLeftY = 300f;
            float upperRightX = 500f;
            float upperRightY = 320f;

            // 4. Create formatted text.  Use the Facades.FormattedText constructor.
            //    Underlining can be added later via a TextState if needed; for the compile‑time fix we just create plain text.
            FormattedText formatted = new FormattedText(
                "Underline Example",
                System.Drawing.Color.Black,
                "Helvetica",
                EncodingType.Winansi,
                false,
                12f);

            // 5. Add the text to the specified pages and rectangle.
            mend.AddText(formatted, targetPages, lowerLeftX, lowerLeftY, upperRightX, upperRightY);

            // 6. Save the modified PDF
            mend.Save(outputPath);
            mend.Close();

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
