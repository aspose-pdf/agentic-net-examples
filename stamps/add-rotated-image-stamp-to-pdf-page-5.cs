using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampPath  = "stamp.png";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Image stamp not found: {stampPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The PDF does not contain page 5.");
                return;
            }

            // Create the ImageStamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                RotateAngle = 90,   // Rotate the image 90 degrees
                Quality     = 90    // JPEG quality (0‑100)
            };

            // Add the stamp to page 5 (Aspose.Pdf uses 1‑based indexing)
            doc.Pages[5].AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp applied and saved to '{outputPath}'.");
    }
}