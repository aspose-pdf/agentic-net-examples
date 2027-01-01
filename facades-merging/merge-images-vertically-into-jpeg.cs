// Merge Multiple Images Vertically into a JPEG
//
// The example reads image files from a folder as FileStreams, adds them to a List<Stream>, and uses
// PdfConverter.MergeImages to combine the images vertically into a single JPEG file.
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
        // Folder containing source images
        const string imagesFolder = "Images";
        // Output merged JPEG file
        const string outputPath = "merged.jpg";

        if (!Directory.Exists(imagesFolder))
        {
            Console.Error.WriteLine($"Folder not found: {imagesFolder}");
            return;
        }

        // Collect FileStreams for each image file
        List<Stream> imageStreams = new List<Stream>();
        try
        {
            foreach (string filePath in Directory.GetFiles(imagesFolder))
            {
                // Accept common image extensions only
                string ext = System.IO.Path.GetExtension(filePath).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp" && ext != ".gif")
                    continue;

                // Open the file as a read‑only stream and add to the list
                FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                imageStreams.Add(fs);
            }

            if (imageStreams.Count == 0)
            {
                Console.Error.WriteLine("No supported image files found in the folder.");
                return;
            }

            // Merge images vertically into a single JPEG.
            // MergeImages returns a Stream that contains the merged image data.
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageStreams,
                ImageFormat.Jpeg,          // Aspose.Pdf.Drawing.ImageFormat
                ImageMergeMode.Vertical,
                null,                      // horizontal size – not used for vertical merge
                null))                     // vertical size – not used for vertical merge
            using (FileStream outFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                mergedStream.CopyTo(outFile);
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Ensure all opened streams are properly disposed
            foreach (var stream in imageStreams)
            {
                stream.Dispose();
            }
        }
    }
}
