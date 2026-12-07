using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "EvenPagesSizes.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Prepare to write the results
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Pages are 1‑based in Aspose.Pdf
                int[] evenPages = { 2, 4, 6 };

                foreach (int pageNumber in evenPages)
                {
                    // Ensure the requested page exists
                    if (pageNumber <= doc.Pages.Count)
                    {
                        // Retrieve page dimensions (Width and Height are in points)
                        double width = doc.Pages[pageNumber].PageInfo.Width;
                        double height = doc.Pages[pageNumber].PageInfo.Height;

                        writer.WriteLine($"Page {pageNumber}: Width={width}, Height={height}");
                    }
                    else
                    {
                        writer.WriteLine($"Page {pageNumber}: does not exist (document has {doc.Pages.Count} pages)");
                    }
                }
            }
        }

        Console.WriteLine($"Page dimensions written to '{outputPath}'.");
    }
}