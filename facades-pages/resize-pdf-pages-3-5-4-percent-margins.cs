// Resize PDF Pages 3-5 with 4% Margins
//
// Loads a PDF, applies a 4% margin to pages 3 through 5, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // kept for potential other uses, not required for resizing

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "resized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF using Document (the recommended way for page manipulation)
            using (Document doc = new Document(inputPath))
            {
                // Loop over pages 3 to 5 (1‑based indexing)
                for (int pageNumber = 3; pageNumber <= 5; pageNumber++)
                {
                    if (pageNumber > doc.Pages.Count)
                    {
                        Console.WriteLine($"Page {pageNumber} does not exist. Skipping.");
                        continue;
                    }

                    Page page = doc.Pages[pageNumber];
                    // 4% of width/height as margin
                    double marginX = page.PageInfo.Width * 0.04;
                    double marginY = page.PageInfo.Height * 0.04;

                    // Apply margins to the page. MarginInfo lives in Aspose.Pdf.
                    page.PageInfo.Margin = new MarginInfo
                    {
                        Left = marginX,
                        Right = marginX,
                        Top = marginY,
                        Bottom = marginY
                    };
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Pages 3‑5 resized with 4% margins. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
