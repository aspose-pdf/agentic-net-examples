// Extract PNG Table Border Images to ZIP
//
// Opens a PDF with Aspose.Pdf, iterates through each page's images, keeps only PNG files (assumed
// table borders), and packages them into a ZIP archive for further analysis.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string zipPath = "table_borders.zip";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // Remove existing archive if present
        if (File.Exists(zipPath))
            File.Delete(zipPath);

        // Open PDF and create ZIP archive
        using (Document doc = new Document(inputPdf))
        using (FileStream zipStream = new FileStream(zipPath, FileMode.CreateNew))
        using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
        {
            int imageCounter = 0;

            // Pages are 1‑based
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    // Save image to a memory stream first
                    using (MemoryStream ms = new MemoryStream())
                    {
                        img.Save(ms);
                        ms.Position = 0;

                        // Keep only PNG images (assumed to be table borders)
                        if (IsPng(ms))
                        {
                            ms.Position = 0; // reset before copying to zip
                            string entryName = $"Page_{i}_Image_{++imageCounter}.png";
                            ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                            using (Stream entryStream = entry.Open())
                            {
                                ms.CopyTo(entryStream);
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"ZIP archive created at '{zipPath}'.");
    }

    // Helper that checks the PNG signature (first 8 bytes)
    private static bool IsPng(Stream stream)
    {
        if (stream == null)
            return false;

        long originalPos = stream.Position;
        try
        {
            byte[] header = new byte[8];
            int read = stream.Read(header, 0, header.Length);
            if (read < header.Length)
                return false;

            return header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                   header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        }
        finally
        {
            // Restore original position so the caller can reuse the stream
            stream.Position = originalPos;
        }
    }
}
