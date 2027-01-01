// Merge Images Vertically with Spacing into JPEG
//
// Shows how to open image streams, merge them vertically with a specified gap using
// PdfConverter.MergeImages, and save the combined result as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;               // PdfConverter
using Aspose.Pdf.Drawing;                // ImageFormat, ImageMergeMode

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Define source image files and the vertical spacing (in pixels).
        // -----------------------------------------------------------------
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };
        int spacing = 15; // vertical gap between images

        // -----------------------------------------------------------------
        // 2. Open each image as a read‑only stream and keep the streams alive
        //    until after the merge operation.
        // -----------------------------------------------------------------
        var imageStreams = new List<Stream>();
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                continue;
            }

            // The stream must stay open for the duration of MergeImages.
            imageStreams.Add(File.OpenRead(path));
        }

        if (imageStreams.Count == 0)
        {
            Console.WriteLine("No images were found to merge.");
            return;
        }

        // -----------------------------------------------------------------
        // 3. Prepare the output file name.
        // -----------------------------------------------------------------
        string outputPath = "merged_vertical.jpg";

        // -----------------------------------------------------------------
        // 4. Merge the images vertically.
        //    PdfConverter.MergeImages is static and returns a Stream.
        //    The last two nullable int parameters represent horizontal and
        //    vertical size/spacing. We pass null for horizontal size and the
        //    desired spacing for the vertical argument.
        // -----------------------------------------------------------------
        using (Stream merged = PdfConverter.MergeImages(
                   imageStreams,
                   ImageFormat.Jpeg,
                   ImageMergeMode.Vertical,
                   null,          // horizontal size – not used
                   spacing))      // vertical spacing between images
        using (FileStream outFile = File.Create(outputPath))
        {
            merged.CopyTo(outFile);
        }

        // -----------------------------------------------------------------
        // 5. Dispose all source streams now that merging is complete.
        // -----------------------------------------------------------------
        foreach (var s in imageStreams)
            s.Dispose();

        Console.WriteLine($"Images merged successfully: {outputPath}");
    }
}
