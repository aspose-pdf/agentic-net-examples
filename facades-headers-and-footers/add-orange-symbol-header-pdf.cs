// Add Orange Symbol Header to PDF using PdfFileStamp
//
// Shows how to load a PDF with PdfFileStamp, create an orange Symbol‑font header using
// FormattedText, add it with a top margin, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades; // FormattedText, FontStyle, EncodingType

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
            // PdfFileStamp implements IDisposable, so wrap it in a using block
            using (PdfFileStamp stamp = new PdfFileStamp())
            {
                // Load the source PDF
                stamp.BindPdf(inputPath);

                // Prepare formatted text for the header.
                // Use the string‑based overload to specify the Symbol font.
                // System.Drawing.Color must be fully qualified because Aspose.Pdf also defines a Color type.
                FormattedText header = new FormattedText(
                    "Sample Header",
                    System.Drawing.Color.Orange, // colour of the text
                    "Symbol",                    // font name (Symbol)
                    EncodingType.Winansi,        // encoding
                    false,                        // do not embed the font
                    12f                           // font size
                );

                // Add the header with a top margin of 7 points
                stamp.AddHeader(header, 7f);

                // Save the modified PDF
                stamp.Save(outputPath);
            }

            Console.WriteLine($"Header added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
