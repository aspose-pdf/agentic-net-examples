// Recompress PDF Images to JPEG Quality 90
//
// Loads a PDF, recompresses all embedded images to JPEG with quality 90 using Aspose.Pdf
// optimization options, and saves the optimized document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_compressed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Create optimization options to recompress all images with JPEG quality 90
                OptimizationOptions opt = OptimizationOptions.All();
                opt.CompressImages = true;
                opt.ImageQuality = 90; // JPEG quality (0‑100)
                opt.RemoveUnusedObjects = true;
                opt.RemoveUnusedStreams = true;
                opt.LinkDuplicateStreams = true;

                // Apply the optimization to the whole document
                doc.OptimizeResources(opt);

                // Save the optimized PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Compressed PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
