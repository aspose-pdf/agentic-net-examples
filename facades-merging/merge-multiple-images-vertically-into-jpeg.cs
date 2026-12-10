// Merge Multiple Images Vertically into a JPEG
//
// Shows how to combine three image streams vertically into a single JPEG using Aspose.Pdf's
// PdfConverter.MergeImages and save the merged image to disk.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;          // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;          // ImageFormat

class Program
{
    static void Main()
    {
        // Input image file paths (must exist)
        const string imgPath1 = "image1.jpg";
        const string imgPath2 = "image2.jpg";
        const string imgPath3 = "image3.jpg";

        // Output merged image path
        const string outputPath = "merged.jpg";

        // Verify that all source images are present
        if (!File.Exists(imgPath1) || !File.Exists(imgPath2) || !File.Exists(imgPath3))
        {
            Console.Error.WriteLine("One or more input image files were not found.");
            return;
        }

        // Open the three image streams inside nested using blocks for deterministic disposal
        using (FileStream stream1 = File.OpenRead(imgPath1))
        using (FileStream stream2 = File.OpenRead(imgPath2))
        using (FileStream stream3 = File.OpenRead(imgPath3))
        {
            // Prepare the list of image streams required by PdfConverter.MergeImages
            List<Stream> imageStreams = new List<Stream> { stream1, stream2, stream3 };

            // Merge the three images vertically into a single JPEG image stream
            // MergeImages is a static method, so call it on the type name.
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageStreams,               // List of source image streams
                ImageFormat.Jpeg,          // Desired output format (Aspose.Pdf.Drawing.ImageFormat)
                ImageMergeMode.Vertical,   // Stack images top‑to‑bottom
                null,                      // Optional width – let Aspose decide
                null))                     // Optional height – let Aspose decide
            {
                // Save the merged JPEG stream to a file
                using (FileStream outFile = File.Create(outputPath))
                {
                    mergedStream.CopyTo(outFile);
                }
            }
        }

        Console.WriteLine($"Merged image saved to '{outputPath}'.");
    }
}
