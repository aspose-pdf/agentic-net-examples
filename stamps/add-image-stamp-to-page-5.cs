// Add Image Stamp to Page 5 of a PDF
//
// Demonstrates loading a PDF, creating an ImageStamp with specific dimensions and background
// setting, adding it to the fifth page, and saving the result.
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
        const string outputPath = "output.pdf";
        const string stampImagePath = "stamp.png";

        // Verify required files exist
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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The PDF contains fewer than 5 pages.");
                    return;
                }

                // Create an ImageStamp with the required properties
                ImageStamp imgStamp = new ImageStamp(stampImagePath)
                {
                    Height = 250,
                    Width = 250,
                    Background = false
                };

                // Add the stamp to page 5
                Page page5 = doc.Pages[5];
                page5.AddStamp(imgStamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Image stamp added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}