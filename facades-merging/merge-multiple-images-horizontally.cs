// Merge Images Horizontally into a JPEG
//
// Shows how to open image files as streams, merge them side‑by‑side using PdfConverter.MergeImages,
// and write the resulting JPEG image to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;          // PdfConverter
using Aspose.Pdf.Drawing;          // ImageFormat, ImageMergeMode

class Program
{
    static void Main()
    {
        // Paths of source images to be merged
        string[] imagePaths = { "image1.jpg", "image2.png", "image3.bmp" };
        // Destination path for the merged image
        string outputPath = "merged.jpg";

        // Verify that all source images exist
        foreach (var path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Image not found: {path}");
                return;
            }
        }

        // Open each image as a read‑only stream
        var imageStreams = new List<Stream>();
        try
        {
            foreach (var path in imagePaths)
            {
                imageStreams.Add(File.OpenRead(path));
            }

            // Merge the images horizontally. The last two nullable size parameters are set to null for defaults.
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageStreams,
                ImageFormat.Jpeg,
                ImageMergeMode.Horizontal,
                null,
                null))
            using (FileStream outFile = File.Create(outputPath))
            {
                mergedStream.CopyTo(outFile);
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all input streams are properly disposed
            foreach (var s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
