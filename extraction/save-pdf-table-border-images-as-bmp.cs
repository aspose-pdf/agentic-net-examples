// Extract Table Border Images from PDF and Save as BMP
//
// Loads a PDF with Aspose.Pdf, iterates over each page's image resources, converts each XImage to a
// System.Drawing.Bitmap, and saves the result as a BMP file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "TableBorderImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                int imageIndex = 0;

                // Pages are 1‑based in Aspose.Pdf
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    Page page = doc.Pages[pageNum];

                    // Iterate over all images on the page (XImageCollection is not a dictionary)
                    foreach (XImage xImg in page.Resources.Images)
                    {
                        // Save the XImage to a memory stream in its native format
                        using (MemoryStream imgStream = new MemoryStream())
                        {
                            xImg.Save(imgStream);
                            imgStream.Position = 0;

                            // Load the stream into a System.Drawing.Bitmap
                            // This operation requires GDI+ (Windows only); wrap in try‑catch for cross‑platform safety
                            try
                            {
                                using (Bitmap bmp = new Bitmap(imgStream))
                                {
                                    string outPath = Path.Combine(outputFolder, $"table_border_{++imageIndex}.bmp");
                                    // Save the bitmap as BMP
                                    bmp.Save(outPath, ImageFormat.Bmp);
                                    Console.WriteLine($"Saved BMP: {outPath}");
                                }
                            }
                            catch (Exception ex) when (ex is TypeInitializationException || ex is DllNotFoundException)
                            {
                                Console.WriteLine("Bitmap operations require GDI+ (Windows). Skipping image extraction on this platform.");
                                return;
                            }
                        }
                    }
                }
            }

            Console.WriteLine("Image extraction completed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}