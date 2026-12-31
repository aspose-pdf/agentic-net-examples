// Convert PDF Page to BMP with Font Substitution and 300 DPI
//
// Demonstrates loading a PDF, configuring font substitutions, setting a 300 DPI resolution, and
// converting page 4 to a BMP image using PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices; // for Resolution
using SysImage = System.Drawing.Image; // disambiguate Image type

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string bmpPath = "page4.bmp";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Configure font substitutions for missing fonts in the source PDF.
        // Use SimpleFontSubstitution – the correct class for Aspose.Pdf 26+.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "LiberationSans"));
        // FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "LiberationSerif"));

        // Use PdfConverter (Aspose.Pdf.Facades) to render a page as an image.
        using (PdfConverter converter = new PdfConverter())
        {
            // Load the PDF document.
            converter.BindPdf(pdfPath);

            // Set the page range – we only need page 4.
            converter.StartPage = 4;
            converter.EndPage   = 4;

            // Set rendering resolution to 300 DPI for high‑quality output.
            converter.Resolution = new Resolution(300);

            // Convert the selected page to a temporary TIFF (PdfConverter does not expose BMP directly).
            string tempTiffPath = Path.GetTempFileName();
            try
            {
                converter.DoConvert();
                converter.SaveAsTIFF(tempTiffPath);

                // Load the generated TIFF and save it as BMP.
                using (SysImage tiffImage = SysImage.FromFile(tempTiffPath))
                {
                    tiffImage.Save(bmpPath, ImageFormat.Bmp);
                }
            }
            finally
            {
                // Clean up the temporary file.
                if (File.Exists(tempTiffPath))
                    File.Delete(tempTiffPath);
            }
        }

        Console.WriteLine($"Page 4 has been saved as BMP to '{bmpPath}'.");
    }
}
