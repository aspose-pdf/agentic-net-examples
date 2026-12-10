// Add Formatted Text to Specific PDF Page
//
// Shows how to bind an existing PDF, create a FormattedText object, place it on page 30, and save
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Create formatted text: "Sample Text" in blue Helvetica, 24pt, not bold
        Aspose.Pdf.Facades.FormattedText formattedText = new Aspose.Pdf.Facades.FormattedText(
            "Sample Text",
            System.Drawing.Color.Blue,
            "Helvetica",
            Aspose.Pdf.Facades.EncodingType.Winansi,
            false,
            24f);

        // Page numbers array – only page 30
        int[] pages = new int[] { 30 };

        // Bind the PDF, add the text, and save
        Aspose.Pdf.Facades.PdfFileMend mend = new Aspose.Pdf.Facades.PdfFileMend();
        mend.BindPdf(inputPath);
        // AddText(formattedText, pages, left, bottom, right, top)
        mend.AddText(formattedText, pages, 100f, 500f, 300f, 550f);
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Added text to page 30 and saved as '{outputPath}'.");
    }
}