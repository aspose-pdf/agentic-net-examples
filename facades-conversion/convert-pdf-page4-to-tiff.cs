// Convert PDF Page 4 to TIFF with Form Fields Rendered
//
// Demonstrates loading a PDF, configuring PdfConverter to convert only page 4 at 300 dpi, and
// saving the result as a TIFF image while automatically rendering form fields.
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
        const string outputPath = "page4.tiff";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document (no FormPresentationMode property in current Aspose.Pdf versions)
        using (Document doc = new Document(inputPath))
        {
            // Initialize the PdfConverter facade and bind the document
            PdfConverter converter = new PdfConverter();
            converter.BindPdf(doc);

            // Convert only page 4, set resolution, and let the converter render form fields by default
            converter.StartPage = 4;
            converter.EndPage = 4;
            converter.Resolution = new Resolution(300);
            // The ConvertFormFields property no longer exists; form fields are rendered automatically.

            // Perform the conversion
            converter.DoConvert();

            // Save the resulting page as a TIFF image
            converter.SaveAsTIFF(outputPath);
        }

        Console.WriteLine($"Page 4 converted to TIFF: {outputPath}");
    }
}
