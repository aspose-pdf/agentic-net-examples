// Merge Images Vertically into a JPEG
//
// Shows how to open image files as streams, collect them in a List<Stream>, and use Aspose.Pdf's
// PdfConverter.MergeImages to combine the images vertically into a single JPEG file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;            // PdfConverter facade
using Aspose.Pdf.Devices;            // ImageMergeMode enum
using Aspose.Pdf.Drawing;            // ImageFormat enum

class Program
{
    static void Main()
    {
        // Folder containing the source images
        const string imagesFolder = @"C:\Images";
        // Output JPEG file that will contain the vertically merged image
        const string outputJpeg = @"C:\Merged\merged.jpg";

        // Validate folder existence
        if (!Directory.Exists(imagesFolder))
        {
            Console.Error.WriteLine($"Folder not found: {imagesFolder}");
            return;
        }

        // Collect all image file paths (you can adjust the filter as needed)
        string[] imageFiles = Directory.GetFiles(imagesFolder, "*.*", SearchOption.TopDirectoryOnly);
        if (imageFiles.Length == 0)
        {
            Console.Error.WriteLine("No image files found in the specified folder.");
            return;
        }

        // List to hold opened streams; they will be disposed after merging
        List<Stream> imageStreams = new List<Stream>();

        try
        {
            // Open each image as a FileStream and add to the list
            foreach (string imgPath in imageFiles)
            {
                // Only process files that are recognized image formats (optional safety check)
                string ext = System.IO.Path.GetExtension(imgPath).ToLowerInvariant();
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp" || ext == ".gif")
                {
                    FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read);
                    imageStreams.Add(fs);
                }
            }

            if (imageStreams.Count == 0)
            {
                Console.Error.WriteLine("No supported image files found to merge.");
                return;
            }

            // Use the static MergeImages method to merge images vertically into a single JPEG
            using (Stream merged = PdfConverter.MergeImages(
                imageStreams,
                ImageFormat.Jpeg,          // Aspose.Pdf.Drawing.ImageFormat
                ImageMergeMode.Vertical,
                null,   // horizontal spacing (not used for vertical merge)
                null)) // vertical spacing (optional, null = default)
            {
                // Write the merged JPEG to the target file
                using (FileStream outFs = new FileStream(outputJpeg, FileMode.Create, FileAccess.Write))
                {
                    merged.CopyTo(outFs);
                }
            }

            Console.WriteLine($"Images merged successfully into: {outputJpeg}");
        }
        finally
        {
            // Ensure all opened streams are properly closed
            foreach (Stream s in imageStreams)
            {
                s.Dispose();
            }
        }
    }
}