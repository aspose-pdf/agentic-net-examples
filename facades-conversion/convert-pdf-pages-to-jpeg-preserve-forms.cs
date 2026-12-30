// Convert PDF Pages to JPEG with Production Form Presentation
//
// The example loads a PDF, binds it to a PdfConverter, sets FormPresentationMode to Production to
// preserve form field appearance, and converts pages 2‑4 to JPEG images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "OutputImages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Initialize the PDF converter and set form presentation mode to Production
                using (PdfConverter converter = new PdfConverter())
                {
                    converter.BindPdf(doc);
                    // Preserve the visual appearance of form fields during conversion
                    converter.FormPresentationMode = FormPresentationMode.Production;

                    // Convert pages 2 through 4 (if they exist) to JPEG images
                    for (int pageNum = 2; pageNum <= 4 && pageNum <= doc.Pages.Count; pageNum++)
                    {
                        string outPath = Path.Combine(outputDir, $"page_{pageNum}.jpg");

                        // JpegDevice does NOT implement IDisposable – instantiate directly
                        var jpegDevice = new JpegDevice(new Resolution(150), 90); // 150 DPI, quality 90

                        // Optional: limit the converter to the current page (not strictly required for JpegDevice)
                        converter.StartPage = pageNum;
                        converter.EndPage = pageNum;

                        using (FileStream outStream = new FileStream(outPath, FileMode.Create, FileAccess.Write))
                        {
                            // Render the specific page to the JPEG device
                            jpegDevice.Process(doc.Pages[pageNum], outStream);
                        }

                        Console.WriteLine($"Page {pageNum} saved as JPEG: {outPath}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
