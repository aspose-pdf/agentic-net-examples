// Convert PDF Page 27 to PNG with Comic Sans Substitution
//
// Loads a PDF, substitutes missing fonts with Comic Sans MS, and renders the 27th page to a PNG
// image at 200 DPI.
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
        const string outputPng = "page27.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Substitute missing fonts with Comic Sans MS.
        // SimpleFontSubstitution maps a source font name to a target font name.
        // Adding a few common source fonts ensures Comic Sans MS is used when the original font cannot be found.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Helvetica", "Comic Sans MS"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Times-Roman", "Comic Sans MS"));
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Comic Sans MS"));

        using (Document pdfDoc = new Document(inputPdf))
        {
            // Aspose.Pdf uses 1‑based page indexing.
            if (pdfDoc.Pages.Count < 27)
            {
                Console.Error.WriteLine("The PDF has fewer than 27 pages.");
                return;
            }

            // Create a PNG device with a resolution of 200 DPI.
            var pngDevice = new PngDevice(new Resolution(200));

            // Render page 27 to a PNG file.
            using (FileStream imageStream = new FileStream(outputPng, FileMode.Create, FileAccess.Write))
            {
                pngDevice.Process(pdfDoc.Pages[27], imageStream);
            }
        }

        Console.WriteLine($"Page 27 has been saved as PNG to '{outputPng}'.");
    }
}
