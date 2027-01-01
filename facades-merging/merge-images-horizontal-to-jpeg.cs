// Merge Images Horizontally into a JPEG
//
// Shows how to load image files as streams, merge them horizontally using PdfConverter.MergeImages,
// and save the resulting JPEG image to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing; // ImageFormat enum lives here

class Program
{
    static void Main()
    {
        // Paths to the source image files
        string[] imagePaths = { "image1.jpg", "image2.png", "image3.bmp" };

        // Create a list of streams for the images
        var imageStreams = new List<Stream>();
        try
        {
            foreach (string path in imagePaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    continue;
                }
                // Open each image file as a read‑only stream
                imageStreams.Add(File.OpenRead(path));
            }

            if (imageStreams.Count == 0)
            {
                Console.Error.WriteLine("No valid images were found to merge.");
                return;
            }

            // Merge the images horizontally using PdfConverter.
            // MergeImages is a static method that returns a Stream.
            using (Stream merged = PdfConverter.MergeImages(
                       imageStreams,
                       ImageFormat.Jpeg,          // Aspose.Pdf.Drawing.ImageFormat
                       ImageMergeMode.Horizontal,
                       null,                      // optional target width (null = original)
                       null))                     // optional target height (null = original)
            using (FileStream outFile = File.Create("merged.jpg"))
            {
                merged.CopyTo(outFile);
            }

            Console.WriteLine("Merged image saved to 'merged.jpg'.");
        }
        finally
        {
            // Ensure all streams are properly disposed
            foreach (var stream in imageStreams)
            {
                stream.Dispose();
            }
        }
    }
}
