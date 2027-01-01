// Convert PDF to Multi‑Page TIFF using PdfFileMend
//
// Shows how to bind a PDF with PdfFileMend and then convert the entire document into a multi‑page
// TIFF image using PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // Added for Resolution

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTiffPath = "output.tiff";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Bind the PDF using PdfFileMend (no modifications required for this task)
            var pdfMend = new PdfFileMend();
            pdfMend.BindPdf(inputPdfPath);

            // Load the document to obtain page count (required for the converter)
            var pdfDocument = new Document(inputPdfPath);

            // Convert the bound PDF to a multi‑page TIFF using PdfConverter
            var converter = new PdfConverter();
            converter.BindPdf(inputPdfPath);
            converter.StartPage = 1;
            converter.EndPage   = pdfDocument.Pages.Count; // convert all pages
            converter.Resolution = new Resolution(300);    // 300 DPI (Resolution comes from Aspose.Pdf.Devices)
            converter.DoConvert();
            converter.SaveAsTIFF(outputTiffPath);

            Console.WriteLine($"PDF converted to multi‑page TIFF: '{outputTiffPath}'");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
