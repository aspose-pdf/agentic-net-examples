// Add Image to PDF Page Using Low-Level Operators
//
// Loads a PDF, adds an image to page 16 using low‑level graphics operators (GSave,
// ConcatenateMatrix, Do, GRestore), and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath  = "image.jpg";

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 16 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 16)
            {
                Console.Error.WriteLine("The document has fewer than 16 pages.");
                return;
            }

            Page page = doc.Pages[16];

            // Add the image to the page's resource dictionary and obtain its name (e.g., "Im1")
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imageName = page.Resources.Images.Add(imgStream);
            }

            // Desired position and size of the image on the page
            double x      = 100; // lower‑left X coordinate
            double y      = 500; // lower‑left Y coordinate
            double width  = 200; // image width
            double height = 150; // image height

            // Insert low‑level PDF operators:
            // GSave – save graphics state
            // ConcatenateMatrix – set transformation matrix for positioning/scaling
            // Do – draw the image resource
            // GRestore – restore graphics state
            page.Contents.Add(new GSave());
            page.Contents.Add(new ConcatenateMatrix(width, 0, 0, height, x, y));
            page.Contents.Add(new Do(imageName));
            page.Contents.Add(new GRestore());

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image added to page 16 and saved as '{outputPath}'.");
    }
}