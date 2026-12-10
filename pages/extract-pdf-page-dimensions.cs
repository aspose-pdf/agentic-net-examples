// Extract Dimensions of Specific PDF Pages
//
// Demonstrates how to open a PDF with Aspose.Pdf, read the MediaBox of pages 4 and 8, calculate
// their width and height, and write the results to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "MultiPageSizes.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 8 pages
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The PDF does not contain 8 pages.");
                return;
            }

            // Retrieve page 4 and page 8 (Aspose.Pdf uses 1‑based indexing)
            Page page4 = doc.Pages[4];
            Page page8 = doc.Pages[8];

            // Get dimensions from the MediaBox rectangle
            Aspose.Pdf.Rectangle rect4 = page4.MediaBox;
            double width4  = rect4.URX - rect4.LLX;
            double height4 = rect4.URY - rect4.LLY;

            Aspose.Pdf.Rectangle rect8 = page8.MediaBox;
            double width8  = rect8.URX - rect8.LLX;
            double height8 = rect8.URY - rect8.LLY;

            // Prepare output lines
            string[] lines =
            {
                $"Page 4: Width = {width4:F2}, Height = {height4:F2}",
                $"Page 8: Width = {width8:F2}, Height = {height8:F2}"
            };

            // Write dimensions to the text file
            File.WriteAllLines(outputTxtPath, lines);
        }

        Console.WriteLine($"Page dimensions saved to '{outputTxtPath}'.");
    }
}