// Merge Multiple Images Horizontally into a JPEG
//
// Demonstrates how to combine several image streams into a single JPEG image arranged side‑by‑side
// using Aspose.Pdf's PdfConverter.MergeImages method.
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
        // Input image file paths – replace with your actual image locations
        string[] imagePaths = { "image1.jpg", "image2.png", "image3.bmp" };
        // Output merged image path
        const string outputPath = "merged_horizontal.jpg";

        // Validate that all input files exist
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Prepare a collection of streams for the images
        List<Stream> imageStreams = new List<Stream>();
        try
        {
            foreach (string path in imagePaths)
            {
                // Open each image as a read‑only FileStream
                imageStreams.Add(File.OpenRead(path));
            }

            // Merge the images using the static MergeImages method.
            // The method returns a Stream that contains the merged image.
            using (Stream mergedStream = PdfConverter.MergeImages(
                       imageStreams,
                       ImageFormat.Jpeg,          // output format
                       ImageMergeMode.Horizontal, // merge direction
                       null,                       // optional horizontal spacing (null = default)
                       null))                      // optional vertical spacing (null = default)
            {
                // Write the merged image to a file
                using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.CopyTo(file);
                }
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all streams are closed even if an exception occurs
            foreach (Stream s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
