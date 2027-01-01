// Merge Multiple Images Vertically into a JPEG
//
// Shows how to collect PNG/JPG files, open them as streams, and use Aspose.Pdf's
// PdfConverter.MergeImages to merge the images vertically and save the result as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Pdf.Facades;               // PdfConverter, ImageMergeMode
using Aspose.Pdf.Drawing;               // ImageFormat (Aspose.Pdf.Drawing.ImageFormat)

class Program
{
    static void Main()
    {
        // Directory containing the source images
        const string imagesDirectory = @"C:\Images";
        // Output JPEG file path
        const string outputJpegPath = @"C:\Result\merged.jpg";

        // Gather image file paths (PNG and JPG)
        string[] imageFiles = Directory.GetFiles(imagesDirectory, "*.*", SearchOption.TopDirectoryOnly)
            .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (imageFiles.Length == 0)
        {
            Console.Error.WriteLine("No image files found in the specified directory.");
            return;
        }

        // Open each image as a read‑only stream and keep them in a list
        List<Stream> imageStreams = new List<Stream>();
        try
        {
            foreach (string file in imageFiles)
            {
                imageStreams.Add(File.OpenRead(file));
            }

            // Merge the images vertically into a single JPEG image.
            // PdfConverter.MergeImages is a static method that returns a Stream.
            // Signature: MergeImages(List<Stream> images, Aspose.Pdf.Drawing.ImageFormat format,
            //                         ImageMergeMode mode, int? horizontalSize, int? verticalSize)
            using (Stream merged = PdfConverter.MergeImages(
                       imageStreams,
                       Aspose.Pdf.Drawing.ImageFormat.Jpeg,   // output format
                       ImageMergeMode.Vertical,               // merge direction
                       null,                                   // optional horizontal spacing
                       null))                                 // optional vertical spacing
            {
                // Write the merged JPEG to the target file
                using (FileStream outFile = new FileStream(outputJpegPath, FileMode.Create, FileAccess.Write))
                {
                    merged.CopyTo(outFile);
                }
            }

            Console.WriteLine($"Merged image saved as JPEG to '{outputJpegPath}'.");
        }
        finally
        {
            // Ensure all opened streams are disposed
            foreach (var s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}
