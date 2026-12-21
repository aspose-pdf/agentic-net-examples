// Render Second PDF Page as GIF (150 DPI)
//
// The example loads a PDF file, extracts the second page, and renders it to a GIF image at 150 DPI
// using Aspose.Pdf.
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
        const string inputPath = "input.pdf";
        const string outputPath = "page2.gif";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (pdfDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Retrieve the second page
            Page page = pdfDoc.Pages[2];

            // Define the desired resolution (150 DPI)
            Resolution resolution = new Resolution(150);

            // GifDevice does NOT implement IDisposable, so instantiate it without a using block
            GifDevice gifDevice = new GifDevice(resolution);

            // Render the page to a GIF file – dispose only the stream
            using (FileStream outStream = File.Create(outputPath))
            {
                gifDevice.Process(page, outStream);
            }
        }

        Console.WriteLine($"Second page rendered to GIF: {outputPath}");
    }
}
