using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ResizedPage.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document contains fewer than 2 pages.");
                return;
            }

            // Access page 2
            Page page2 = doc.Pages[2];

            // Set the new page size in points (1 point = 1/72 inch)
            page2.PageInfo.Width = 597.6;
            page2.PageInfo.Height = 842.4;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Resized page saved to '{outputPath}'.");
    }
}