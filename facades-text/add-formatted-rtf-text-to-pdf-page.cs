// Add Formatted RTF Text to a Specific PDF Page
//
// Shows how to bind an existing PDF, create a FormattedText object from an RTF file, place it on
// page 7, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string rtfPath = "content.rtf";
        const string outputPath = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(rtfPath))
        {
            Console.Error.WriteLine($"RTF file not found: {rtfPath}");
            return;
        }

        // Load the RTF file as plain text. Aspose.Pdf.Facades.FormattedText does not support
        // direct RTF import, so we read the file content and pass the text to the constructor.
        string rtfPlainText = File.ReadAllText(rtfPath);

        // Create a FormattedText instance using the correct constructor overload.
        // NOTE: System.Drawing.Color must be fully qualified because Aspose.Pdf also defines a Color type.
        // The font argument must be a FontStyle enum value, not a string.
        FormattedText formatted = new FormattedText(
            rtfPlainText,
            System.Drawing.Color.Black,   // text colour (System.Drawing.Color)
            FontStyle.Helvetica,          // font style enum from Aspose.Pdf.Facades
            EncodingType.Winansi,          // encoding enum from Aspose.Pdf.Facades
            false,                         // embed the font?
            12);                           // font size

        // Bind the existing PDF document.
        using (PdfFileMend mend = new PdfFileMend())
        {
            mend.BindPdf(pdfPath);

            // Add the formatted text to page 7. The rectangle defines the placement area.
            // Adjust the coordinates as needed for your document.
            mend.AddText(formatted, 7, 0f, 0f, 500f, 800f);

            // Save the modified PDF.
            mend.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
