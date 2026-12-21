// Convert PDF Pages to EMF Images
//
// Shows how to load a PDF, create an EmfDevice with a 200 DPI resolution, and save each page as an
// individual EMF file.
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
        const string outputFolder = "EmfPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // EmfDevice is a concrete image device; it does NOT implement IDisposable.
            // Create it once with the required resolution (200 DPI).
            var emfDevice = new EmfDevice(new Resolution(200));

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                // Build the output EMF file name for the current page
                string emfPath = Path.Combine(outputFolder, $"Page_{pageNumber}.emf");

                // Process the current page and write the EMF data to a file stream
                using (FileStream fs = File.Create(emfPath))
                {
                    emfDevice.Process(pdfDoc.Pages[pageNumber], fs);
                }

                Console.WriteLine($"Page {pageNumber} saved as EMF: {emfPath}");
            }
        }

        Console.WriteLine("PDF to EMF conversion completed.");
    }
}
