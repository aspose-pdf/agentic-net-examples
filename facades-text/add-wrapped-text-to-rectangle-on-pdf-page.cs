// Add Wrapped Text to Specific Rectangle on PDF Page
//
// Shows how to bind an existing PDF with PdfFileMend, set word‑wrap mode, and insert formatted text
// inside a defined rectangle on page 11 before saving the document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileMend does NOT implement IDisposable; do NOT wrap in using
        PdfFileMend mend = new PdfFileMend();

        // Bind the existing PDF document
        mend.BindPdf(inputPath);

        // Set word‑wrap mode to wrap by words
        mend.WrapMode = WordWrapMode.ByWords;

        // Text to add on page 11
        string text = "Sample accessible text placed inside the rectangle.";

        // Create a FormattedText object – required by AddText overload
        FormattedText formatted = new FormattedText(text);

        // Add the text using the overload that takes coordinates (llx, lly, urx, ury)
        // Rectangle lower‑left (150,250) – upper‑right (450,550)
        mend.AddText(formatted, 11, 150f, 250f, 450f, 550f);

        // Save the modified PDF
        mend.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
