// Merge JPEG Images Horizontally into a Single JPEG
//
// Shows how to open multiple JPEG files as streams, merge them side‑by‑side using Aspose.Pdf's
// PdfConverter.MergeImages, and write the combined image to a new JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Directory containing the source JPEG files
        const string inputDirectory = "Images";
        // Path for the merged output JPEG
        const string outputPath = "merged.jpg";

        if (!Directory.Exists(inputDirectory))
        {
            Console.Error.WriteLine($"Input directory not found: {inputDirectory}");
            return;
        }

        // Gather all JPEG files in the directory
        string[] jpegFiles = Directory.GetFiles(inputDirectory, "*.jpg");
        if (jpegFiles.Length == 0)
        {
            Console.Error.WriteLine("No JPEG files found to merge.");
            return;
        }

        // Open each JPEG as a read‑only FileStream
        List<Stream> inputStreams = new List<Stream>();
        try
        {
            foreach (string file in jpegFiles)
            {
                inputStreams.Add(File.OpenRead(file));
            }

            // Merge the images horizontally.
            // MergeImages is static and returns a Stream containing the merged image.
            // Parameters: list of streams, output format, merge mode, optional horizontal/vertical size.
            using (Stream mergedStream = PdfConverter.MergeImages(
                       inputStreams,
                       Aspose.Pdf.Drawing.ImageFormat.Jpeg,
                       Aspose.Pdf.Facades.ImageMergeMode.Horizontal,
                       null,
                       null))
            {
                // Write the merged image to the output file
                using (FileStream outFile = File.Create(outputPath))
                {
                    mergedStream.CopyTo(outFile);
                }
            }

            Console.WriteLine($"Merged image saved to '{outputPath}'.");
        }
        finally
        {
            // Ensure all input streams are closed
            foreach (Stream s in inputStreams)
            {
                s.Dispose();
            }
        }
    }
}