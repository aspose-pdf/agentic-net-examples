// Extract Images from PDF with Page Numbers
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page's image resources, and save
// each image to a file named with its page number and image index.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                Page page = pdfDoc.Pages[pageNumber];
                int imageIndex = 1;

                // Iterate directly over the XImage collection (not a dictionary)
                foreach (XImage img in page.Resources.Images)
                {
                    // Build the output file name
                    string fileName = $"page{pageNumber}_img{imageIndex}.png";
                    string outputPath = Path.Combine(outputFolder, fileName);

                    // Save the image – XImage.Save expects a Stream, not a file path
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs);
                    }

                    Console.WriteLine($"Saved image: {outputPath}");
                    imageIndex++;
                }
            }
        }

        Console.WriteLine("Image extraction completed.");
    }
}
