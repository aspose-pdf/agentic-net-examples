// Retrieve Page 14 Dimensions from PDF
//
// The example opens a PDF with Aspose.Pdf, verifies it has at least 14 pages, reads the width and
// height of page 14, and writes those dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "Page14Info.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Open the PDF document with deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify the document has at least 14 pages (pages are 1‑based)
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("The document contains fewer than 14 pages.");
                return;
            }

            // Retrieve page 14
            Page page14 = doc.Pages[14];

            // Get page dimensions (in points)
            double width = page14.PageInfo.Width;
            double height = page14.PageInfo.Height;

            // Prepare the output text
            string info = $"Page 14 dimensions:{Environment.NewLine}" +
                          $"Width = {width} pt{Environment.NewLine}" +
                          $"Height = {height} pt";

            // Write the information to a text file
            File.WriteAllText(outputPath, info);
            Console.WriteLine($"Page 14 info saved to '{outputPath}'.");
        }
    }
}