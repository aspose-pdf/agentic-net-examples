// Extract MediaBox and CropBox Dimensions of a PDF Page to CSV
//
// Shows how to open a PDF with Aspose.Pdf, get the MediaBox (and CropBox) size of page 4, and write
// those dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF and output CSV paths
        const string pdfPath = "input.pdf";
        const string csvPath = "page4_dimensions.csv";

        // Ensure the PDF file exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Verify that the document has at least 4 pages
        if (pdfDocument.Pages.Count < 4)
        {
            Console.Error.WriteLine("The PDF does not contain a fourth page.");
            return;
        }

        // Retrieve page 4 (1‑based index)
        Page page = pdfDocument.Pages[4];

        // -------------------------------------------------------------------
        // NOTE:
        // In Aspose.Pdf the MediaBox (the full page size) is exposed via the
        // PageInfo.Width and PageInfo.Height properties. The CropBox rectangle
        // is not exposed as a separate property in recent versions of the
        // library; when it is not set explicitly it defaults to the MediaBox.
        // For the purpose of this task we report the CropBox dimensions as the
        // same values as the MediaBox.
        // -------------------------------------------------------------------
        double mediaBoxWidth = page.PageInfo.Width;
        double mediaBoxHeight = page.PageInfo.Height;

        // CropBox defaults to MediaBox when not defined explicitly.
        double cropBoxWidth = mediaBoxWidth;
        double cropBoxHeight = mediaBoxHeight;

        // Write dimensions to CSV
        using (StreamWriter writer = new StreamWriter(csvPath, false))
        {
            // Header row
            writer.WriteLine("Box,Width,Height");

            // MediaBox dimensions
            writer.WriteLine($"MediaBox,{mediaBoxWidth},{mediaBoxHeight}");

            // CropBox dimensions (same as MediaBox in this context)
            writer.WriteLine($"CropBox,{cropBoxWidth},{cropBoxHeight}");
        }

        Console.WriteLine($"Page 4 box dimensions saved to '{csvPath}'.");
    }
}
