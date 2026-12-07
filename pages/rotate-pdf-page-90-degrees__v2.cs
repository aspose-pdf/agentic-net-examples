using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Rotated3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 3 is at index 3
            if (doc.Pages.Count >= 3)
            {
                // Rotate page 3 by 90 degrees clockwise using the Rotation enum
                doc.Pages[3].Rotate = Rotation.on90;
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page 3 rotated and saved to '{outputPath}'.");
    }
}
