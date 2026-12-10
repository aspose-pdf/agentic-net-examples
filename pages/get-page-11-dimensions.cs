// Retrieve Page 11 Dimensions from a PDF
//
// Loads a PDF, verifies it has at least 11 pages, extracts the width and height of page 11, and
// writes the dimensions to a text file.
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
        const string outputPath = "Page11Dimensions.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify the document contains at least 11 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("The document has fewer than 11 pages.");
                return;
            }

            // Retrieve page 11
            Page page11 = doc.Pages[11];

            // Get page dimensions (points)
            double width = page11.PageInfo.Width;
            double height = page11.PageInfo.Height;

            // Prepare the text to be saved
            string content = $"Page 11 dimensions:{Environment.NewLine}Width: {width} pt{Environment.NewLine}Height: {height} pt";

            // Write dimensions to a text file
            File.WriteAllText(outputPath, content);
        }

        Console.WriteLine($"Page 11 dimensions saved to '{outputPath}'.");
    }
}