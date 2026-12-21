// Convert PDF Pages to EMF Images
//
// Shows how to load a PDF document and convert each page into a separate EMF image file using
// Aspose.Pdf's EmfDevice with default resolution.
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
        const string outputDir = "EmfPages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Concrete device (EmfDevice) does NOT implement IDisposable – instantiate once and reuse.
            var emfDevice = new EmfDevice(); // default resolution

            // Aspose.Pdf uses 1‑based page indexing
            for (int pageNumber = 1; pageNumber <= pdfDoc.Pages.Count; pageNumber++)
            {
                string outPath = Path.Combine(outputDir, $"page_{pageNumber}.emf");
                // Create a file stream for the output EMF file
                using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                {
                    // Process the page with the EMF device – this writes the EMF image to the stream
                    emfDevice.Process(pdfDoc.Pages[pageNumber], fs);
                }
            }
        }

        Console.WriteLine("PDF successfully converted to EMF images.");
    }
}
