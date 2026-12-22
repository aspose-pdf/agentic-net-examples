// Extract Images from PDF and Save to Folder
//
// Loads a PDF document, iterates through each page to find embedded images, and saves each image as
// a PNG file in a designated output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputFolder = "PDF_Images";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                int imageIndex = 0;

                // Aspose.Pdf uses 1‑based page indexing
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];

                    // Iterate over images on the page (XImageCollection is not a dictionary)
                    foreach (XImage img in page.Resources.Images)
                    {
                        // Default to PNG – Aspose.Pdf core API does not expose image format directly
                        const string ext = "png";

                        // Build a unique file name for each extracted image
                        string fileName = $"page{pageNum}_img{++imageIndex}.{ext}";
                        string outputPath = Path.Combine(outputFolder, fileName);

                        // Save the image to disk via a FileStream (XImage.Save expects a Stream)
                        using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            img.Save(fs);
                        }

                        Console.WriteLine($"Saved image: {outputPath}");
                    }
                }

                if (imageIndex == 0)
                    Console.WriteLine("No images were found in the PDF.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
