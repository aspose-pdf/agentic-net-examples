// Convert PDF Pages to EMF Images Preserving Original Dimensions
//
// Demonstrates how to convert each page of a PDF document to an EMF image while keeping the
// original page size by configuring the resolution to 72 DPI.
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
        const string outputFolder = "EMF_Output";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Use a resolution that matches PDF points (1 point = 1/72 inch)
            // This keeps the EMF size identical to the original page dimensions.
            Resolution resolution = new Resolution(72);

            // EmfDevice is a concrete device but does NOT implement IDisposable, so no using block.
            EmfDevice emfDevice = new EmfDevice(resolution);

            // Iterate over pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];

                // Build the EMF file name for the current page
                string emfPath = Path.Combine(outputFolder, $"Page_{i}.emf");

                // Convert the single page to EMF using the configured device
                emfDevice.Process(page, emfPath);
            }
        }

        Console.WriteLine("PDF successfully converted to EMF images.");
    }
}
