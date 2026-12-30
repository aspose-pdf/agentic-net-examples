// Convert PDF Pages to GIF Images Using PdfConverter
//
// Shows how to load a PDF with Aspose.Pdf, set the PdfConverter start page to 1, and convert each
// page of the document to a GIF image saved in an output folder.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // PdfConverter also implements IDisposable, so wrap it in using
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the loaded PDF to the converter
                converter.BindPdf(pdfDoc);

                // Set the conversion range – start from the first page
                converter.StartPage = 1;
                // Convert all pages; EndPage defaults to the last page if not set,
                // but we set it explicitly for clarity
                converter.EndPage = pdfDoc.Pages.Count;

                // Iterate through the selected page range
                for (int pageNumber = converter.StartPage; pageNumber <= converter.EndPage; pageNumber++)
                {
                    // Use an image device (e.g., PNG) to render the page into a memory stream
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // You can adjust the resolution as needed
                        var device = new PngDevice(new Resolution(150));
                        device.Process(pdfDoc.Pages[pageNumber], ms);
                        ms.Position = 0;

                        // Load the rendered image into a System.Drawing.Image
                        using (System.Drawing.Image pageImage = System.Drawing.Image.FromStream(ms))
                        {
                            // Build the output file name (e.g., Page_1.gif)
                            string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.gif");

                            // Save the image in GIF format
                            pageImage.Save(outputPath, System.Drawing.Imaging.ImageFormat.Gif);
                        }
                    }
                }

                // Close the converter (optional, but good practice)
                converter.Close();
            }
        }

        Console.WriteLine($"All pages have been converted to GIF images in '{outputFolder}'.");
    }
}
