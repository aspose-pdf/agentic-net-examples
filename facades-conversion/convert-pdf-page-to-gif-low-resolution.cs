// Convert PDF Page to GIF with Low DPI and Font Substitution
//
// Demonstrates loading a PDF, applying a font substitution, converting page 5 to a low‑resolution
// (72 DPI) image using PdfConverter, and saving it as a GIF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;               // System.Drawing.Image, Bitmap
using System.Drawing.Imaging;      // ImageFormat
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;          // Resolution
using Aspose.Pdf.Text;             // SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "page5.gif";
        const string tempTiffPath = "page5.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Font substitution – replace missing Helvetica with Arial
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Arial"));

        // Convert page 5 to an image using PdfConverter (cross‑platform workflow)
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document
            converter.BindPdf(inputPath);

            // Convert only page 5
            converter.StartPage = 5;
            converter.EndPage   = 5;

            // Low resolution (72 DPI)
            converter.Resolution = new Resolution(72);

            // Perform the conversion
            converter.DoConvert();

            // Save the result as a single‑page TIFF (the only page we asked for)
            converter.SaveAsTIFF(tempTiffPath);
        }

        // Load the generated TIFF and re‑save it as GIF
        using (System.Drawing.Image tiffImage = System.Drawing.Image.FromFile(tempTiffPath))
        {
            // Ensure we work with the first frame only (TIFF may contain multiple frames)
            var frame = new System.Drawing.Bitmap(tiffImage);
            frame.Save(outputPath, ImageFormat.Gif);
        }

        // Clean up the temporary TIFF file
        if (File.Exists(tempTiffPath))
        {
            File.Delete(tempTiffPath);
        }

        Console.WriteLine($"Page 5 has been saved as GIF to '{outputPath}'.");
    }
}
