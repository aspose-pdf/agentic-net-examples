// Merge Multiple Images Horizontally into a JPEG
//
// Demonstrates collecting image streams, merging them horizontally with PdfConverter.MergeImages
// using JPEG format, and saving the merged image to a file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;          // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;          // ImageFormat (Aspose enum)

class Program
{
    static void Main()
    {
        // Paths to source images
        string[] imagePaths = { "image1.jpg", "image2.png", "image3.bmp" };
        // Output merged image path
        const string outputPath = "merged.jpg";

        // Verify all source images exist
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Image not found: {path}");
                return;
            }
        }

        // Collect streams for each image
        List<Stream> imageStreams = new List<Stream>();
        try
        {
            foreach (string path in imagePaths)
            {
                // Open each image as a read‑only FileStream
                imageStreams.Add(File.OpenRead(path));
            }

            // MergeImages is a static method – no need to instantiate PdfConverter
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageStreams,
                ImageFormat.Jpeg,          // Aspose.Pdf.Drawing.ImageFormat
                ImageMergeMode.Horizontal,
                null,                      // horizontal size (auto)
                null))                     // vertical size (auto)
            {
                // Write the merged image to the output file
                using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.CopyTo(outFile);
                }
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all opened image streams are closed
            foreach (Stream s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
