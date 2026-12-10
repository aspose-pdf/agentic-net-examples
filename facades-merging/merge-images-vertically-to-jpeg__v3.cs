// Merge Images Vertically into a JPEG
//
// The example reads supported image files from a folder, opens each as a FileStream, merges them
// vertically using Aspose.Pdf's PdfConverter.MergeImages, and writes the combined image to a JPEG
// file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades; // ImageMergeMode
using Aspose.Pdf.Drawing; // ImageFormat

class Program
{
    static void Main()
    {
        const string imagesFolder = "Images";

        if (!Directory.Exists(imagesFolder))
        {
            Console.Error.WriteLine($"Folder not found: {imagesFolder}");
            return;
        }

        // Collect supported image files (case‑insensitive)
        string[] imagePaths = Directory.GetFiles(imagesFolder, "*.*")
            .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".tif", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".tiff", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (imagePaths.Length == 0)
        {
            Console.Error.WriteLine("No image files found in the specified folder.");
            return;
        }

        // Open each image as a FileStream and keep them in a list.
        var imageStreams = new List<Stream>(imagePaths.Length);
        try
        {
            foreach (var path in imagePaths)
            {
                imageStreams.Add(new FileStream(path, FileMode.Open, FileAccess.Read));
            }

            // Merge the images vertically into a single JPEG image.
            // PdfConverter.MergeImages is a static method that returns a Stream.
            using (Stream mergedStream = PdfConverter.MergeImages(
                       imageStreams,
                       ImageFormat.Jpeg,
                       ImageMergeMode.Vertical,
                       null,
                       null))
            {
                const string jpegResultPath = "result.jpg";
                using (var file = new FileStream(jpegResultPath, FileMode.Create, FileAccess.Write))
                {
                    mergedStream.CopyTo(file);
                }
            }

            Console.WriteLine("Images merged into JPEG successfully.");
        }
        finally
        {
            // Ensure all FileStreams are disposed to release file handles
            foreach (var s in imageStreams)
            {
                s?.Dispose();
            }
        }
    }
}
