// Merge Multiple Images Vertically into a JPEG
//
// Opens image files as streams, merges them vertically using Aspose.Pdf's PdfConverter.MergeImages,
// and saves the combined result as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;               // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;               // ImageFormat (Aspose enum)

class Program
{
    static void Main()
    {
        // Input image file paths (replace with actual file names)
        string[] imagePaths = { "image1.jpg", "image2.jpg", "image3.jpg" };
        // Output merged JPEG file
        const string outputPath = "merged.jpg";

        // Validate input files exist
        foreach (string path in imagePaths)
        {
            if (!File.Exists(path))
            {
                Console.Error.WriteLine($"Input file not found: {path}");
                return;
            }
        }

        // Open each image as a FileStream (read‑only)
        FileStream[] inputStreams = new FileStream[imagePaths.Length];
        try
        {
            for (int i = 0; i < imagePaths.Length; i++)
            {
                inputStreams[i] = new FileStream(imagePaths[i], FileMode.Open, FileAccess.Read);
            }

            // Convert the array to a List<Stream> as required by MergeImages
            List<Stream> streamList = new List<Stream>(inputStreams);

            // MergeImages is static and returns a Stream. Use the Aspose.ImageFormat enum.
            using (Stream mergedStream = PdfConverter.MergeImages(
                streamList,
                ImageFormat.Jpeg,          // Aspose.Pdf.Drawing.ImageFormat
                ImageMergeMode.Vertical,
                null,   // horizontal resolution (optional)
                null    // vertical resolution (optional)
            ))
            using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                mergedStream.CopyTo(outFile);
            }

            Console.WriteLine($"Images merged vertically and saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all input streams are closed even if an exception occurs
            foreach (FileStream fs in inputStreams)
            {
                fs?.Dispose();
            }
        }
    }
}
