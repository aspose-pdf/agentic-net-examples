// Merge Multiple Images Horizontally into a JPEG
//
// Demonstrates how to merge several image streams into a single JPEG image using Aspose.Pdf's
// PdfConverter.MergeImages with a horizontal layout and save the result to a file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing; // ImageFormat, ImageMergeMode

class Program
{
    static void Main()
    {
        // Paths to source images
        string[] imageFiles = { "image1.jpg", "image2.jpg", "image3.jpg" };
        string outputPath = "merged.jpg";

        // Verify that all source images exist
        foreach (var path in imageFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Open each image as a read‑only stream
        List<Stream> imageStreams = new List<Stream>();
        try
        {
            foreach (var path in imageFiles)
            {
                imageStreams.Add(File.OpenRead(path));
            }

            // MergeImages is a static method that returns a Stream containing the merged image.
            using (Stream merged = PdfConverter.MergeImages(
                imageStreams,
                ImageFormat.Jpeg,          // Aspose.Pdf.Drawing.ImageFormat
                ImageMergeMode.Horizontal, // merge direction
                null,                       // optional horizontal size (null = default)
                null))                      // optional vertical size (null = default)
            using (FileStream outFile = File.Create(outputPath))
            {
                merged.CopyTo(outFile);
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all opened streams are properly closed
            foreach (var stream in imageStreams)
            {
                stream.Dispose();
            }
        }
    }
}
