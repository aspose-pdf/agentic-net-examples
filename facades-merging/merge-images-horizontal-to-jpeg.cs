// Merge Images Horizontally into a JPEG
//
// Creates a list of image streams, merges them side‑by‑side using PdfConverter.MergeImages with
// ImageMergeMode.Horizontal, and saves the combined JPEG image to disk.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;          // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;          // ImageFormat

class Program
{
    static void Main()
    {
        // Paths to the source image files
        string[] imagePaths = { "image1.jpg", "image2.png", "image3.bmp" };
        // Output JPEG file
        const string outputPath = "merged_horizontal.jpg";

        // Verify that all source images exist
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Create a list of streams for the images
        List<Stream> imageStreams = new List<Stream>();
        try
        {
            foreach (string path in imagePaths)
            {
                // Open each file for reading and add its stream to the list
                imageStreams.Add(File.OpenRead(path));
            }

            // Merge the images horizontally using the static MergeImages method
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageStreams,
                ImageFormat.Jpeg,
                ImageMergeMode.Horizontal,
                null,
                null))
            {
                // Write the merged JPEG data to disk
                using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.CopyTo(file);
                }
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all opened streams are properly disposed
            foreach (Stream s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
