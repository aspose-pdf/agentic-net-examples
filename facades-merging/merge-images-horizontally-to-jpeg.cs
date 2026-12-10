// Merge Multiple Images Horizontally into a JPEG
//
// Shows how to open image files as streams, merge them horizontally using PdfConverter.MergeImages
// with JPEG format, and write the merged result to a JPEG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Facades;          // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;          // ImageFormat

class Program
{
    static void Main()
    {
        // Input image file paths
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };
        // Output merged image path
        const string outputPath = "merged.jpg";

        // Validate input files
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"File not found: {path}");
                return;
            }
        }

        // Open each image as a read‑only FileStream
        Stream[] imageStreams = new Stream[imagePaths.Length];
        try
        {
            for (int i = 0; i < imagePaths.Length; i++)
            {
                imageStreams[i] = new FileStream(imagePaths[i], FileMode.Open, FileAccess.Read);
            }

            // Convert the array to a List<Stream> because the API expects a List
            List<Stream> imageList = new List<Stream>(imageStreams);

            // Merge images horizontally using JPEG format.
            // PdfConverter.MergeImages is a **static** method, so call it on the type.
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageList,
                ImageFormat.Jpeg,
                ImageMergeMode.Horizontal,
                null,
                null))
            {
                // Write the merged JPEG to the output file
                using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.Position = 0; // ensure stream is at the beginning
                    mergedStream.CopyTo(outFile);
                }
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all input streams are closed
            foreach (Stream s in imageStreams)
            {
                s?.Dispose();
            }
        }
    }
}
