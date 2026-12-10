// Merge Images Vertically into a JPEG
//
// Shows how to open image files as streams, merge them vertically using
// Aspose.Pdf.Facades.PdfConverter.MergeImages, and save the combined result as a JPEG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing; // ImageFormat enum for Aspose

class Program
{
    static void Main()
    {
        // Input image file paths (replace with actual paths)
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };
        // List to hold opened FileStreams
        List<Stream> imageStreams = new List<Stream>();

        try
        {
            // Open each image file as a read‑only FileStream
            foreach (string path in imagePaths)
            {
                if (!File.Exists(path))
                {
                    Console.Error.WriteLine($"File not found: {path}");
                    return;
                }
                // Keep the stream open until merging is done
                imageStreams.Add(File.OpenRead(path));
            }

            // Merge the images vertically into a single JPEG image using the static method.
            using (Stream mergedStream = PdfConverter.MergeImages(
                       imageStreams,
                       ImageFormat.Jpeg,               // Aspose.Pdf.Drawing.ImageFormat
                       ImageMergeMode.Vertical,
                       null,   // page width (optional)
                       null)) // page height (optional)
            {
                // Save the merged JPEG to disk
                const string outputPath = "merged_output.jpg";
                using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.CopyTo(outFile);
                }
                Console.WriteLine($"Merged image saved to '{outputPath}'.");
            }
        }
        finally
        {
            // Ensure all opened image streams are properly disposed
            foreach (Stream s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
