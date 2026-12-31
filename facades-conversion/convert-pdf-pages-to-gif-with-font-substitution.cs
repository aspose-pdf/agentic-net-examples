// Convert PDF Pages to GIF with Font Substitution
//
// Demonstrates loading a PDF, optionally setting the form presentation mode, adding a font
// substitution, and converting pages 1‑3 to GIF images using PdfConverter and GifDevice.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "GifPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Load the PDF document, set form presentation mode (if supported) and add font substitution
        using (Document doc = new Document(inputPdf))
        {
            // NOTE: In some Aspose.PDF versions the FormPresentationMode property is not available.
            // If the property exists, the following line can be uncommented:
            // doc.Form.PresentationMode = FormPresentationMode.Production;

            // Add a font substitution (replace missing "Arial" with "Helvetica")
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("Arial", "Helvetica"));

            // Initialize the PdfConverter, bind the document and configure the page range
            PdfConverter converter = new PdfConverter();
            converter.BindPdf(doc);
            converter.StartPage = 1;
            converter.EndPage = 3;
            // Optional: set resolution for the output images
            converter.Resolution = new Resolution(150);

            // Create a concrete GifDevice (devices are not IDisposable, so no using block)
            GifDevice gifDevice = new GifDevice(converter.Resolution);

            // Convert each selected page to a GIF image using GifDevice (cross‑platform)
            for (int pageNum = converter.StartPage; pageNum <= converter.EndPage; pageNum++)
            {
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNum}.gif");
                gifDevice.Process(doc.Pages[pageNum], outputPath);
                Console.WriteLine($"Saved page {pageNum} as GIF to '{outputPath}'.");
            }
        }
    }
}
