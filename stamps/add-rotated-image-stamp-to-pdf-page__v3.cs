// Add Rotated Image Stamp to PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with a 45° rotation and background placement,
// adding it to the first page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string stampPath  = "stamp.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an ImageStamp from the image file
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                // Rotate the stamp by 45 degrees
                RotateAngle = 45,
                // Place the stamp in the foreground (false) or background (true)
                Background = true
            };

            // Access the first page (pages are 1‑based)
            Page page = doc.Pages[1];

            // Add the stamp to the page
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added and saved to '{outputPath}'.");
    }
}