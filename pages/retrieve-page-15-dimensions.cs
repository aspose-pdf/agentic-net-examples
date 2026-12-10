// Retrieve Page 15 Dimensions from PDF
//
// Shows how to open a PDF with Aspose.Pdf, verify that page 15 exists, read its width and height,
// and write those dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Page15Info.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 15 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document contains fewer than 15 pages.");
                return;
            }

            // Retrieve the 15th page
            Page page15 = doc.Pages[15];

            // Get page dimensions (in points)
            double width = page15.PageInfo.Width;
            double height = page15.PageInfo.Height;

            // Prepare the text to be saved
            string content = $"Page 15 dimensions:{Environment.NewLine}" +
                             $"Width = {width} pt{Environment.NewLine}" +
                             $"Height = {height} pt";

            // Write the dimensions to a text file
            File.WriteAllText(outputPath, content);
        }

        Console.WriteLine($"Page 15 dimensions saved to '{outputPath}'.");
    }
}