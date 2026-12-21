// Render PDF Page 14 to PNG with Times New Roman Fallback
//
// Shows how to render the 14th page of a PDF to a PNG image at 300 DPI while applying a fallback
// font substitution to Times New Roman using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Text; // FontRepository and SimpleFontSubstitution

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPng = "page14.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Register a fallback substitution that maps any missing font to Times New Roman.
        // This effectively makes Times New Roman the default font when the PDF does not embed a font.
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("*", "Times New Roman"));

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdf))
        {
            // Access the 14th page (Aspose.Pdf uses 1‑based indexing).
            Page page = doc.Pages[14];

            // Set the rendering resolution to 300 DPI.
            Resolution resolution = new Resolution(300);
            PngDevice pngDevice = new PngDevice(resolution);

            // Render the page to a memory stream.
            using (MemoryStream pngStream = new MemoryStream())
            {
                pngDevice.Process(page, pngStream);
                // Write the PNG data directly to a file.
                File.WriteAllBytes(outputPng, pngStream.ToArray());
            }
        }

        Console.WriteLine($"Page 14 rendered to PNG at '{outputPng}'.");
    }
}
