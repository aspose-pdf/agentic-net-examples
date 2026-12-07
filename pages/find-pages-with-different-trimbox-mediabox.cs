using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "pages_with_trimbox_diff.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // List to hold page numbers where TrimBox differs from MediaBox
            List<string> differingPages = new List<string>();

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // TrimBox and MediaBox are Rectangle objects
                Aspose.Pdf.Rectangle trim = page.TrimBox;
                Aspose.Pdf.Rectangle media = page.MediaBox;

                // Compare the rectangle coordinates; if any differ, record the page number
                bool boxesEqual = trim.LLX == media.LLX &&
                                  trim.LLY == media.LLY &&
                                  trim.URX == media.URX &&
                                  trim.URY == media.URY;

                if (!boxesEqual)
                {
                    differingPages.Add(i.ToString());
                }
            }

            // Write the page numbers to a text file (one per line)
            File.WriteAllLines(outputTxtPath, differingPages);
            Console.WriteLine($"Pages with differing TrimBox/MediaBox saved to '{outputTxtPath}'.");
        }
    }
}