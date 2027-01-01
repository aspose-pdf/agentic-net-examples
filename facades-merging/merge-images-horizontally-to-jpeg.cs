// Merge Multiple Images Horizontally into a JPEG
//
// Demonstrates how to open image files as streams, merge them side‑by‑side using Aspose.Pdf's
// PdfConverter.MergeImages with JPEG format, and save the result to a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;               // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;               // ImageFormat enum
using AsposeImageFormat = Aspose.Pdf.Drawing.ImageFormat; // alias for clarity

class Program
{
    static void Main()
    {
        // Paths to the source image files (must exist on disk)
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };

        // Verify that all image files are present
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Image file not found: {path}");
                return;
            }
        }

        // Open each image file as a read‑only Stream
        var openedStreams = new List<Stream>();
        try
        {
            foreach (string path in imagePaths)
                openedStreams.Add(File.OpenRead(path));

            // Merge the image streams horizontally.
            // MergeImages is a **static** method that returns a Stream.
            using (Stream merged = PdfConverter.MergeImages(
                       openedStreams,
                       AsposeImageFormat.Jpeg,          // correct enum type
                       ImageMergeMode.Horizontal,       // horizontal layout
                       null,                            // horizontal spacing (optional)
                       null))                           // vertical spacing (optional)
            using (FileStream outFile = File.Create("merged_output.jpg"))
            {
                // Copy the merged image stream to the output JPEG file.
                merged.CopyTo(outFile);
            }
        }
        finally
        {
            // Ensure all streams are closed even if an exception occurs
            foreach (Stream s in openedStreams)
                s.Dispose();
        }

        Console.WriteLine("Images merged and saved to 'merged_output.jpg'.");
    }
}
