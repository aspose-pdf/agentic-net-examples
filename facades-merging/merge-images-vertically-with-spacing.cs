// Merge Images Vertically with Spacing and Save as JPEG
//
// Demonstrates how to load multiple image files, merge them vertically with a specified spacing
// using PdfConverter.MergeImages, and save the result as a JPEG image.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;               // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;               // ImageFormat (Aspose.Pdf.Drawing.ImageFormat)

class Program
{
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Define source image files and desired spacing (in points)
        // -----------------------------------------------------------------
        string[] imageFiles = { "image1.jpg", "image2.png", "image3.bmp" };
        int spacing = 15; // vertical space between images (points)

        // -----------------------------------------------------------------
        // 2. Load each image into a read‑only stream collection
        // -----------------------------------------------------------------
        List<Stream> imageStreams = new List<Stream>();
        foreach (string path in imageFiles)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                continue;
            }

            // Open the file for reading; the stream will be closed later
            imageStreams.Add(File.OpenRead(path));
        }

        if (imageStreams.Count == 0)
        {
            Console.Error.WriteLine("No valid images were found. Exiting.");
            return;
        }

        // -----------------------------------------------------------------
        // 3. Merge the images vertically using PdfConverter.MergeImages
        // -----------------------------------------------------------------
        // MergeImages is a **static** method that returns a Stream containing the
        // merged image. The signature is:
        //   Stream MergeImages(List<Stream> images,
        //                      Aspose.Pdf.Drawing.ImageFormat format,
        //                      ImageMergeMode mode,
        //                      int? horizontalSize,
        //                      int? verticalSize)
        // The last two nullable integers represent optional spacing/size. We
        // provide `null` for horizontal spacing and the required `spacing`
        // for vertical spacing.
        try
        {
            using (Stream merged = PdfConverter.MergeImages(
                       imageStreams,
                       ImageFormat.Jpeg,
                       ImageMergeMode.Vertical,
                       null,          // horizontal spacing – not needed
                       spacing))      // vertical spacing between images
            {
                string outputPath = "merged_output.jpg";
                using (FileStream outFile = File.Create(outputPath))
                {
                    merged.CopyTo(outFile);
                }
                Console.WriteLine($"Images merged vertically and saved as JPEG: {outputPath}");
            }
        }
        finally
        {
            // -----------------------------------------------------------------
            // 4. Release all file streams
            // -----------------------------------------------------------------
            foreach (Stream s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
