// Set Image Alternate Text in PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through pages and image resources, assign
// descriptive alternate text to each image, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths for input and output PDF files
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Descriptive alternate text to assign to the selected image
        const string altText = "A high‑resolution photograph of a city skyline at sunset.";

        // Load the PDF inside a using block to ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate through all pages (1‑based indexing)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // Iterate over the image resources on the current page
                foreach (XImage img in page.Resources.Images)
                {
                    // Set the alternate text for the image.
                    // The method requires the page reference as the second argument.
                    img.TrySetAlternativeText(altText, page);

                    // If you only want to set alt text for the first image, break out of loops:
                    // break; // exit foreach
                }

                // Uncomment the following line to stop after processing the first page:
                // break; // exit for
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated image alt text to '{outputPath}'.");
    }
}