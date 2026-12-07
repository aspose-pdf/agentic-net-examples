using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "rotated_last_page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            int lastPageIndex = doc.Pages.Count;

            if (lastPageIndex > 0)
            {
                // Rotate the last page 90 degrees clockwise
                Page lastPage = doc.Pages[lastPageIndex];
                lastPage.Rotate = Rotation.on90;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated PDF to '{outputPath}'.");
    }
}