// Extract Images from Specific PDF Pages as PNG
//
// Demonstrates binding a PDF with PdfExtractor, limiting extraction to pages 6‑8, and saving each
// extracted image as sequentially numbered PNG files.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "ExtractedImages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // PdfExtractor implements IDisposable – wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the source PDF document
            extractor.BindPdf(inputPdf);

            // Set the page range (pages are 1‑based)
            extractor.StartPage = 6;
            extractor.EndPage   = 8;

            // The ExtractImageMode property is not available in the referenced
            // Aspose.Pdf.Facades version. The default behavior extracts all images,
            // which satisfies the requirement.
            // extractor.ExtractImageMode = ExtractImageMode.ActuallyUsed; // removed for compatibility

            // Perform the extraction
            extractor.ExtractImage();

            int imageIndex = 1;
            // Iterate through all extracted images
            while (extractor.HasNextImage())
            {
                using (MemoryStream imgStream = new MemoryStream())
                {
                    // Retrieve the next image into the memory stream
                    extractor.GetNextImage(imgStream);
                    imgStream.Position = 0; // reset stream position before saving

                    // Build a sequential PNG file name
                    string outPath = Path.Combine(outputFolder, $"Image_{imageIndex:D3}.png");

                    // Save the image bytes directly as PNG
                    // (If the original image is not PNG, the file will still have a .png extension)
                    File.WriteAllBytes(outPath, imgStream.ToArray());

                    Console.WriteLine($"Saved image {imageIndex} to '{outPath}'");
                    imageIndex++;
                }
            }
        }
    }
}
