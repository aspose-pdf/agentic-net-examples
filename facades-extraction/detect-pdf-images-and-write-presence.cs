// Detect Images in PDF and Write Presence Result
//
// Loads a PDF, uses Aspose.Pdf.Facades.PdfExtractor to check if any images are present, and writes
// a simple text result indicating the presence or absence of images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string outputResultPath = "image_presence.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // PdfExtractor implements IDisposable, so wrap it in a using block
        using (PdfExtractor extractor = new PdfExtractor())
        {
            // Bind the PDF document to the extractor
            extractor.BindPdf(inputPdfPath);

            // Prepare the extractor to work with images
            extractor.ExtractImage();

            bool imageFound = false;

            // Iterate through all extracted images; stop as soon as one is found
            while (extractor.HasNextImage())
            {
                imageFound = true;
                // GetNextImage requires a destination (stream or file path).
                // We use a MemoryStream because we only need to advance the pointer.
                using (var ms = new MemoryStream())
                {
                    extractor.GetNextImage(ms);
                }
                break; // we only need to know that at least one image exists
            }

            // Write the detection result to the output file
            string resultText = imageFound ? "Images present" : "No images found";
            File.WriteAllText(outputResultPath, resultText);
        }

        Console.WriteLine($"Image detection result written to '{outputResultPath}'.");
    }
}
