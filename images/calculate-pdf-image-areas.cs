// Calculate Image Areas in PDF Pages
//
// Loads a PDF, iterates through each page's image resources, computes the width × height area for
// every image, and writes the results to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "image_areas.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        var lines = new List<string>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                int imageIndex = 0;

                // Iterate over images; the collection yields XImage objects directly
                foreach (XImage img in page.Resources.Images)
                {
                    imageIndex++;

                    double width = img.Width;   // width in points
                    double height = img.Height; // height in points
                    double area = width * height;

                    string line = $"Page {pageNum}, Image {imageIndex}: Width={width:F2}, Height={height:F2}, Area={area:F2}";
                    lines.Add(line);
                }
            }
        }

        // Write results to a text file
        File.WriteAllLines(outputTxtPath, lines);
        Console.WriteLine($"Image area information saved to '{outputTxtPath}'.");
    }
}