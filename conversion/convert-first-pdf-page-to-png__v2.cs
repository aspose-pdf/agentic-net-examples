// Convert First PDF Page to PNG with Arial Substitution
//
// Demonstrates loading a PDF, substituting missing fonts with Arial, and rendering the first page
// to a 300 DPI PNG image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPng = "page1.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdf))
        {
            // Substitute missing fonts with Arial (if Arial is installed on the system)
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Arial"));
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times New Roman", "Arial"));

            // Create a PNG device with 300 DPI. Devices are not IDisposable, so do NOT wrap in a using block.
            var pngDevice = new PngDevice(new Resolution(300))
            {
                TransparentBackground = true // optional, makes background transparent
            };

            // Convert only the first page (pages are 1‑based)
            using (FileStream outStream = File.Create(outputPng))
            {
                pngDevice.Process(doc.Pages[1], outStream);
            }
        }

        Console.WriteLine($"First page saved as PNG to '{outputPng}'.");
    }
}