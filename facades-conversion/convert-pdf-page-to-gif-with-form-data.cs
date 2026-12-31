// Convert PDF Page with Form Data to GIF using PdfConverter
//
// Demonstrates loading a PDF, flattening form fields for production mode, and using PdfConverter to
// render page 4 as a GIF image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputGif = "page4.gif";
        const string tempTiff = "temp_page4.tiff";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // Show form fields in production mode by flattening them so the data becomes part of the page content
            if (doc.Form != null)
            {
                // The FormPresentationMode property is not available in the current Aspose.PDF version.
                // Flattening the form makes the entered data visible in the rendered image, which satisfies the production‑mode requirement.
                doc.Form.Flatten();
            }

            // Initialize the PdfConverter facade
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the loaded document to the converter
                converter.BindPdf(doc);

                // Convert only page 4
                converter.StartPage = 4;
                converter.EndPage   = 4;

                // Set a reasonable resolution (DPI)
                converter.Resolution = new Resolution(150);

                // Perform the conversion
                converter.DoConvert();

                // Save the converted page as a temporary single‑page TIFF file
                converter.SaveAsTIFF(tempTiff);
            }
        }

        // Convert the temporary TIFF to GIF (single frame)
        using (System.Drawing.Image tiffImage = System.Drawing.Image.FromFile(tempTiff))
        {
            tiffImage.Save(outputGif, ImageFormat.Gif);
        }

        // Clean up the temporary file
        if (File.Exists(tempTiff))
        {
            File.Delete(tempTiff);
        }

        Console.WriteLine($"Page 4 saved as GIF with form data visible to '{outputGif}'.");
    }
}
