// Merge Multiple Images Vertically into JPEG
//
// Shows how to merge three image streams vertically using PdfConverter.MergeImages and save the
// result as a JPEG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf.Drawing; // ImageFormat, ImageMergeMode
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string imgPath1 = "image1.jpg";
        const string imgPath2 = "image2.jpg";
        const string imgPath3 = "image3.jpg";
        const string outputPath = "merged_vertical.jpg";

        if (!File.Exists(imgPath1) || !File.Exists(imgPath2) || !File.Exists(imgPath3))
        {
            Console.Error.WriteLine("One or more source images are missing.");
            return;
        }

        // Open the image files as streams
        using (FileStream stream1 = File.OpenRead(imgPath1))
        using (FileStream stream2 = File.OpenRead(imgPath2))
        using (FileStream stream3 = File.OpenRead(imgPath3))
        {
            // Prepare the list of image streams
            List<Stream> imageStreams = new List<Stream> { stream1, stream2, stream3 };

            // Merge the three images vertically using the static PdfConverter.MergeImages method
            using (Stream mergedStream = PdfConverter.MergeImages(
                imageStreams,               // List of input image streams
                ImageFormat.Jpeg,          // Output format (Aspose.Pdf.Drawing.ImageFormat)
                ImageMergeMode.Vertical,   // Stack images vertically
                null,                      // horizontal spacing (optional, use default)
                null))                     // vertical spacing (optional, use default)
            {
                // Write the merged image to the output file
                using (FileStream outFile = File.Create(outputPath))
                {
                    mergedStream.CopyTo(outFile);
                }
            }
        }

        Console.WriteLine($"Merged image saved to '{outputPath}'.");
    }
}
