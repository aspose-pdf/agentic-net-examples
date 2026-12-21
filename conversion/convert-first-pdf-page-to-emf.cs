// Convert First PDF Page to EMF Image
//
// Shows how to load a PDF, ensure it has pages, and render the first page as a single EMF file
// using Aspose.Pdf's EmfDevice.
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
        const string outputPath = "page1.emf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Verify that the PDF contains at least one page
            if (pdfDoc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF document has no pages.");
                return;
            }

            // Create an EMF device with a specific resolution (e.g., 300 DPI)
            Resolution resolution = new Resolution(300);
            EmfDevice emfDevice = new EmfDevice(resolution);

            // Render the first page of the PDF to the EMF device and save to file
            emfDevice.Process(pdfDoc.Pages[1], outputPath);
        }

        Console.WriteLine($"First page saved as EMF to '{outputPath}'.");
    }
}