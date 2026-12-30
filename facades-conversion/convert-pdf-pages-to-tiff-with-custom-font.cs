// Convert PDF Pages to TIFF with Custom Font Mapping
//
// Demonstrates loading a PDF, registering a custom font substitution, setting a page range and
// resolution, and converting the selected pages to separate TIFF images using PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices; // needed for Resolution

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string customFontPath = "customfont.ttf"; // path to the custom TrueType/OpenType font file
        const string outputPattern = "page_{0}.tiff";   // pattern for output TIFF files

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        if (!File.Exists(customFontPath))
        {
            Console.Error.WriteLine($"Font file not found: {customFontPath}");
            return;
        }

        // Register the custom font by adding a substitution entry.
        // The first argument is the font name used inside the PDF.
        // The second argument can be the font file path or the family name of the font.
        // Here we use the full path to ensure the custom font is found.
        FontRepository.Substitutions.Add(
            new SimpleFontSubstitution(
                "CustomFontNameInPdf", // <-- replace with the exact font name used in the PDF
                customFontPath));

        // Load the PDF document
        Document pdfDocument = new Document(pdfPath);

        // Initialise the PdfConverter with the loaded document
        using (PdfConverter converter = new PdfConverter())
        {
            converter.BindPdf(pdfDocument);

            // Define the page range and rendering resolution
            converter.StartPage = 5;
            converter.EndPage   = 7;
            converter.Resolution = new Resolution(150); // DPI

            // Prepare the conversion (required before calling GetNextImage/SaveAs*)
            converter.DoConvert();

            // Convert each page in the specified range to a separate TIFF image.
            for (int page = converter.StartPage; page <= converter.EndPage; page++)
            {
                string outFile = string.Format(outputPattern, page);
                // GetNextImage infers the image format from the file extension, so we use ".tiff".
                converter.GetNextImage(outFile);
                Console.WriteLine($"Saved page {page} as {outFile}");
            }

            // Release resources held by the converter
            converter.Close();
        }
    }
}
