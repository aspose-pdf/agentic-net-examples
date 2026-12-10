// Extract Every Fourth Page from a PDF
//
// Shows how to iterate through a PDF, select every fourth page, copy those pages into a new
// document, and save the resulting file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "every_fourth_page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load source PDF and create an empty target PDF
        using (Document source = new Document(inputPath))
        using (Document target = new Document())
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= source.Pages.Count; i++)
            {
                // Select every fourth page (4, 8, 12, …)
                if (i % 4 == 0)
                {
                    // Add a copy of the selected page to the target document
                    target.Pages.Add(source.Pages[i]);
                }
            }

            // Save the new document containing only the selected pages
            target.Save(outputPath);
        }

        Console.WriteLine($"Created '{outputPath}' with every fourth page from '{inputPath}'.");
    }
}