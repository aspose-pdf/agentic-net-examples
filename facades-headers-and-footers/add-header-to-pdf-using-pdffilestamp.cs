// Add Header to PDF Using PdfFileStamp
//
// Demonstrates binding an existing PDF, creating a multi‑line formatted header, adding it with a
// top margin, and saving the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using System.Drawing;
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create formatted header text. The first line is supplied to the constructor;
        // additional lines are added with AddNewLineText.
        var header = new FormattedText(
            "Report",
            Color.Black,
            "Arial",
            EncodingType.Winansi,
            false,
            12);
        header.AddNewLineText("Confidential");

        // Bind the source PDF, add the header with a top margin of 15 points, and save.
        var stamper = new PdfFileStamp();
        stamper.BindPdf(inputPath);
        stamper.AddHeader(header, 15);
        stamper.Save(outputPath);
        stamper.Close();

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
