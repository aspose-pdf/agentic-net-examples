// Get Page 10 Dimensions from PDF
//
// Shows how to open a PDF with Aspose.Pdf, retrieve the width and height of page 10, and write
// those dimensions to a text file.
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
        const string outputTxtPath = "Page10Size.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document has fewer than 10 pages.");
                return;
            }

            // Retrieve page 10
            Page page10 = doc.Pages[10];

            // Page dimensions are available via PageInfo (units are points)
            double width = page10.PageInfo.Width;
            double height = page10.PageInfo.Height;

            // Prepare output text
            string output = $"Page 10 dimensions (points):{Environment.NewLine}Width = {width}{Environment.NewLine}Height = {height}";

            // Write dimensions to the text file
            File.WriteAllText(outputTxtPath, output);
        }

        Console.WriteLine($"Page 10 size written to '{outputTxtPath}'.");
    }
}