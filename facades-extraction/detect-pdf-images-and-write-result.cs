// Detect Images in PDF and Write Result to File
//
// Loads a PDF with Aspose.Pdf.Facades.PdfExtractor, extracts images, checks for any image using
// HasNextImage, and writes the true/false outcome to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "has_images.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            using (PdfExtractor extractor = new PdfExtractor())
            {
                extractor.BindPdf(inputPdf);
                extractor.ExtractImage();

                bool hasImage = extractor.HasNextImage();

                File.WriteAllText(outputTxt, hasImage.ToString().ToLowerInvariant());
                Console.WriteLine($"Image presence written to '{outputTxt}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}