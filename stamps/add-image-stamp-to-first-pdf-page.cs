// Add Image Stamp to First PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with specific dimensions and background
// settings, adding it to the first page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an ImageStamp and set required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Height = 90,
                Width = 90,
                Background = false
            };

            // Page indexing is 1‑based; get the first page
            Page page = doc.Pages[1];
            // Add the stamp to the page
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}