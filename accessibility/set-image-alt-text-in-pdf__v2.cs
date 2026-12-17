// Set Image Alternative Text in PDF for Accessibility
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating through pages and image resources,
// assigning alternative text to each image, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string altText    = "Description of the image content";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Iterate over each page in the document
                foreach (Page page in doc.Pages)
                {
                    // Iterate over each image resource on the page
                    foreach (XImage img in page.Resources.Images)
                    {
                        // Set the alternative text for the image
                        img.TrySetAlternativeText(altText, page);
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with updated image alt text to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}