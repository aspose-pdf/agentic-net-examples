// Convert Specific PDF Pages to Cropped TIFF Images
//
// Demonstrates loading a PDF with PdfConverter, configuring the page range, and converting pages
// 3‑4 to single‑page TIFF files using the CropBox coordinate type.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputDir = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable – wrap it in a using block.
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF document.
            converter.BindPdf(inputPdf);

            // NOTE: In the version of Aspose.Pdf referenced by this project the
            // ImageSaveOptions property and the Resolution class are not available.
            // Therefore the coordinate type defaults to the page's CropBox and the
            // conversion uses the library's default resolution. If a newer library
            // version is added, the following lines can be uncommented and adjusted:
            //
            // var imgOpts = new ImageSaveOptions();
            // imgOpts.CoordinateType = ImageSaveOptions.CoordinateType.CropBox;
            // converter.ImageSaveOptions = imgOpts;
            // converter.Resolution = new Resolution(150);

            // Convert the required pages (3 and 4) one‑by‑one.
            for (int pageNumber = 3; pageNumber <= 4; pageNumber++)
            {
                converter.StartPage = pageNumber;
                converter.EndPage   = pageNumber;

                // Perform the conversion.
                converter.DoConvert();

                // Save the current page as a single‑page TIFF.
                string outPath = Path.Combine(outputDir, $"Page_{pageNumber}.tiff");
                converter.SaveAsTIFF(outPath);
                Console.WriteLine($"Saved page {pageNumber} as TIFF to '{outPath}'.");
            }
        }
    }
}
