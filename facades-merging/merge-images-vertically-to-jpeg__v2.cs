// Merge Multiple Images Vertically into a JPEG
//
// Shows how to open image files as streams, merge them vertically using PdfConverter.MergeImages
// with JPEG format, and save the combined image to a JPEG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades; // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing; // ImageFormat

class Program
{
    static void Main()
    {
        // Paths of the source images
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };
        // Destination JPEG file
        const string outputPath = "merged.jpg";

        // Verify that all source files exist
        foreach (var path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Open each image as a stream and keep them for merging
        var streams = new List<Stream>();
        try
        {
            foreach (var path in imagePaths)
            {
                // Open read‑only stream; using is avoided here to keep the list alive
                streams.Add(new FileStream(path, FileMode.Open, FileAccess.Read));
            }

            // Merge images vertically; result is a Stream containing a JPEG
            // MergeImages is a static method.
            using (Stream mergedStream = PdfConverter.MergeImages(
                streams,
                ImageFormat.Jpeg,
                ImageMergeMode.Vertical,
                null,
                null))
            {
                // Write the merged JPEG to the output file
                using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.Position = 0;
                    mergedStream.CopyTo(outFile);
                }
            }
        }
        finally
        {
            // Ensure all input streams are properly disposed
            foreach (var s in streams)
            {
                s.Dispose();
            }
        }

        Console.WriteLine($"Merged image saved to '{outputPath}'.");
    }
}
