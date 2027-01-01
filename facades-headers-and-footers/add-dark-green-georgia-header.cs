// Add Dark Green Georgia Header to PDF
//
// Shows how to bind a PDF with PdfFileStamp, create a dark‑green Georgia header using
// FormattedText, apply a top margin, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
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

        // PdfFileStamp works with a bound PDF, not directly with a file path.
        using (var stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);

            // FormattedText constructor – use the overload that accepts a font name string.
            // Fully qualify System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color.
            var header = new FormattedText(
                "Document Header",
                System.Drawing.Color.DarkGreen,
                "Georgia",
                EncodingType.Winansi,
                false,
                12f);

            // Add the header with a top margin of 14 points.
            stamp.AddHeader(header, 14f);

            // Save the modified PDF.
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Header added and saved to '{outputPath}'.");
    }
}
