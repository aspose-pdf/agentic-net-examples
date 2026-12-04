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
            // Aspose.Pdf uses 1‑based page indexing; page 3 is the third page
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            Page pageThree = doc.Pages[3];

            // Ensure the page actually contains images
            if (pageThree.Resources.Images.Count == 0)
            {
                Console.WriteLine("Page 3 contains no images to delete.");
            }
            else
            {
                // Delete a specific image.
                // Here we delete the first image (index 1) on the page.
                // XImageCollection.Delete expects a 1‑based index.
                pageThree.Resources.Images.Delete(1);
                Console.WriteLine("Deleted image 1 from page 3.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}