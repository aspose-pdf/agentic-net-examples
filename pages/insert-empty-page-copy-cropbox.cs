// Insert Empty Page and Copy CropBox from Page 4
//
// Demonstrates how to add a new blank page to a PDF, copy the CropBox dimensions from an existing
// page (page 4), and save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Insert a new empty page at the end of the document
            Page newPage = doc.Pages.Add();

            // Ensure the source page (page 4) exists
            if (doc.Pages.Count >= 4)
            {
                Page sourcePage = doc.Pages[4]; // 1‑based indexing

                // Copy the CropBox from page 4 to the newly inserted page
                newPage.CropBox = new Aspose.Pdf.Rectangle(
                    sourcePage.CropBox.LLX,
                    sourcePage.CropBox.LLY,
                    sourcePage.CropBox.URX,
                    sourcePage.CropBox.URY);
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 4 pages; cannot copy CropBox.");
            }

            // Save the modified document; Save() is called inside the using block
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}