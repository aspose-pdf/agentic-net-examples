// Convert PDF Pages to PNG Images Using PdfConverter
//
// Shows how to load a PDF with PdfConverter, iterate through its pages and save each page as a PNG
// image file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Drawing; // kept for possible ImageFormat usage

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "Pages";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);

        // PdfConverter implements IDisposable, so wrap it in a using block
        using (PdfConverter converter = new PdfConverter())
        {
            // Bind the source PDF file
            converter.BindPdf(inputPath);

            // Start the conversion process
            converter.DoConvert();

            int pageNumber = 1;
            // Use HasNextImage to know when we are out of pages
            while (converter.HasNextImage())
            {
                // Fully qualify System.IO.Path to avoid ambiguity with Aspose.Pdf.Drawing.Path
                string outPath = System.IO.Path.Combine(outputDir, $"Page_{pageNumber}.png");

                // In the Aspose.Pdf version used, GetNextImage(string) saves the page as PNG by default.
                // The overload that accepts ImageFormat is not available, so we call the parameter‑less overload.
                converter.GetNextImage(outPath);

                Console.WriteLine($"Saved page {pageNumber} to {outPath}");
                pageNumber++;
            }
        }
    }
}
