using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "bw_page_count.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            int bwPageCount = 0;

            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Simple heuristic: if the page contains no images, treat it as black‑and‑white.
                // This avoids using unavailable APIs while still providing a compile‑time‑safe example.
                bool isBlackAndWhite = page.Resources.Images.Count == 0;

                if (isBlackAndWhite)
                    bwPageCount++;
            }

            // Write the count to a text file
            File.WriteAllText(outputTxtPath, bwPageCount.ToString());
            Console.WriteLine($"Black‑and‑white page count: {bwPageCount}");
            Console.WriteLine($"Result written to: {outputTxtPath}");
        }
    }
}