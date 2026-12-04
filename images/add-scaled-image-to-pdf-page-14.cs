using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // ImageStamp lives here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 14)
            {
                Console.Error.WriteLine("The PDF does not contain page 14.");
                return;
            }

            // Create an ImageStamp and scale it by 0.5 on both axes.
            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                // Uniform scaling – equivalent to a 0.5 × 0.5 matrix.
                Zoom = 0.5,
                // Keep the stamp in the foreground (over existing content).
                Background = false,
                // Position at the lower‑left corner (origin). Adjust if needed.
                XIndent = 0,
                YIndent = 0
            };

            // Add the stamp to page 14.
            Page page14 = doc.Pages[14];
            page14.AddStamp(imgStamp);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image added to page 14 and saved as '{outputPath}'.");
    }
}
