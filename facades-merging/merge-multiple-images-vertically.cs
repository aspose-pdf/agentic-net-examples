// Merge Multiple Images Vertically into a JPEG
//
// Demonstrates how to open three image streams, merge them vertically using
// PdfConverter.MergeImages, and save the resulting JPEG image to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;          // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;          // ImageFormat (Aspose enum)

class Program
{
    static void Main()
    {
        // Paths to the source images
        const string imgPath1 = "image1.jpg";
        const string imgPath2 = "image2.jpg";
        const string imgPath3 = "image3.jpg";

        // Output merged image path
        const string outputPath = "merged.jpg";

        // Verify that all source images exist
        if (!File.Exists(imgPath1) || !File.Exists(imgPath2) || !File.Exists(imgPath3))
        {
            Console.Error.WriteLine("One or more source image files are missing.");
            return;
        }

        // Open the three image streams
        var streams = new List<Stream>
        {
            File.OpenRead(imgPath1),
            File.OpenRead(imgPath2),
            File.OpenRead(imgPath3)
        };

        try
        {
            // Merge the images vertically. The method is static and returns a Stream.
            // Pass null for horizontalSize and verticalSize to use defaults.
            using (Stream merged = PdfConverter.MergeImages(
                       streams,
                       ImageFormat.Jpeg,
                       ImageMergeMode.Vertical,
                       null,
                       null))
            using (FileStream outFile = File.Create(outputPath))
            {
                merged.CopyTo(outFile);
            }
        }
        finally
        {
            // Ensure all input streams are closed
            foreach (var s in streams) s.Dispose();
        }

        Console.WriteLine($"Merged image saved to '{outputPath}'.");
    }
}
