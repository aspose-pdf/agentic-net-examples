// Convert PDF Pages to PNG with Custom Font Substitution
//
// Demonstrates loading a PDF, adding a font substitution mapping, binding it to PdfConverter, and
// converting each page to PNG images.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging; // for ImageFormat
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices; // Resolution

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "PageImages";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Add custom font substitution mapping
            // Example: map a missing font named "MyCustomFont" to the system font "Arial"
            FontRepository.Substitutions.Add(new SimpleFontSubstitution("MyCustomFont", "Arial"));

            // Initialize PdfConverter facade and bind it to the loaded document
            using (PdfConverter converter = new PdfConverter())
            {
                converter.BindPdf(doc);

                // Configure conversion parameters
                converter.StartPage = 1;
                converter.EndPage = doc.Pages.Count;
                converter.Resolution = new Resolution(150); // DPI

                // Prepare the converter for image extraction
                converter.DoConvert();

                // Iterate through all pages using the HasNextImage / GetNextImage pattern
                int pageNumber = converter.StartPage;
                while (converter.HasNextImage())
                {
                    string outputPath = Path.Combine(outputFolder, $"page_{pageNumber}.png");
                    // Convert the current page to PNG and save to file
                    converter.GetNextImage(outputPath, ImageFormat.Png);
                    pageNumber++;
                }

                // Unbind the document (optional, done automatically on disposal)
                converter.Close();
            }
        }

        Console.WriteLine($"All pages have been converted to PNG images in '{outputFolder}'.");
    }
}
