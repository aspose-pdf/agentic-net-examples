// Merge Multiple Images Vertically into a JPEG
//
// Demonstrates how to open several image files as streams, merge them vertically using Aspose.Pdf's
// PdfConverter, and save the result as a single JPEG image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;               // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;               // ImageFormat enum
using AsposeImageFormat = Aspose.Pdf.Drawing.ImageFormat; // alias to avoid conflict with System.Drawing

class Program
{
    static void Main()
    {
        const string imgPath1 = "image1.jpg";
        const string imgPath2 = "image2.jpg";
        const string imgPath3 = "image3.jpg";
        const string outputPath = "merged.jpg";

        // Ensure the source images exist
        if (!File.Exists(imgPath1) || !File.Exists(imgPath2) || !File.Exists(imgPath3))
        {
            Console.Error.WriteLine("One or more input images not found.");
            return;
        }

        // Open the three images as streams and collect them in a list
        var streams = new List<Stream>
        {
            File.OpenRead(imgPath1),
            File.OpenRead(imgPath2),
            File.OpenRead(imgPath3)
        };

        try
        {
            // MergeImages is a static method:
            //   PdfConverter.MergeImages(List<Stream> images, Aspose.Pdf.Drawing.ImageFormat format,
            //                            ImageMergeMode mode, int? horizontalSize, int? verticalSize) -> Stream
            // We want JPEG output, vertical stacking, and default spacing (null, null).
            using (Stream merged = PdfConverter.MergeImages(
                       streams,
                       AsposeImageFormat.Jpeg,
                       ImageMergeMode.Vertical,
                       null,
                       null))
            using (FileStream outFile = File.Create(outputPath))
            {
                merged.CopyTo(outFile);
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Dispose the input streams regardless of success/failure
            foreach (var s in streams)
                s.Dispose();
        }
    }
}
