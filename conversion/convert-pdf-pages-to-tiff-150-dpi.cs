// Convert PDF Pages to TIFF Images at 150 DPI
//
// Shows how to load a PDF with Aspose.Pdf, iterate through its pages, and render each page to a
// separate TIFF file using TiffDevice with a resolution of 150 DPI.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Create a TiffDevice with the required DPI (150)
            // TiffDevice does NOT implement IDisposable, so we do NOT wrap it in a using statement.
            var tiffDevice = new TiffDevice(new Resolution(150));

            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                // Build the output TIFF file name for the current page
                string tiffPath = Path.Combine(outputFolder, $"Page_{pageNum}.tiff");

                // Create a file stream for the TIFF output and let the device render the page into it
                using (FileStream fs = new FileStream(tiffPath, FileMode.Create, FileAccess.Write))
                {
                    tiffDevice.Process(pdfDoc.Pages[pageNum], fs);
                }

                Console.WriteLine($"Saved page {pageNum} as TIFF: {tiffPath}");
            }
        }

        Console.WriteLine("PDF to TIFF conversion completed.");
    }
}
