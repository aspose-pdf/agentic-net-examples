// Merge Images Vertically into a JPEG
//
// Shows how to open image files as streams, merge them vertically using PdfConverter.MergeImages
// with JPEG format, and write the merged result to a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;               // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;               // ImageFormat

class Program
{
    static void Main()
    {
        // Input image file paths (replace with your actual files)
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };

        // Verify that each image exists and open it as a read‑only stream
        var imageStreams = new List<Stream>();
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Image file not found: {path}");
                // Clean up any streams that were already opened
                foreach (var s in imageStreams) s.Dispose();
                return;
            }

            // Open the file as a stream; keep it open until after merging
            imageStreams.Add(File.OpenRead(path));
        }

        // Destination JPEG file
        string outputPath = "merged_output.jpg";

        try
        {
            // MergeImages is a **static** method. It returns a Stream that contains the merged image.
            // Signature: MergeImages(List<Stream> images, ImageFormat format, ImageMergeMode mode,
            //                         int? horizontalSize, int? verticalSize)
            using (Stream merged = PdfConverter.MergeImages(
                       imageStreams,
                       ImageFormat.Jpeg,
                       ImageMergeMode.Vertical,
                       null,   // horizontal spacing (null = default)
                       null)) // vertical spacing (null = default)
            using (FileStream outFile = File.Create(outputPath))
            {
                merged.CopyTo(outFile);
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all opened streams are closed
            foreach (var s in imageStreams) s.Dispose();
        }
    }
}
