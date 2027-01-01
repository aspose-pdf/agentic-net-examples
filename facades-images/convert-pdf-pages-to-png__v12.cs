// Convert Specific PDF Pages to PNG Using PdfFileMend and PdfConverter
//
// Shows how to bind a PDF with PdfFileMend and then convert pages 42 and 43 into separate PNG
// images using PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string outputPng42 = "page_42.png";
        const string outputPng43 = "page_43.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Bind the PDF using PdfFileMend (no IDisposable implementation)
        PdfFileMend mend = new PdfFileMend();
        mend.BindPdf(inputPdf);
        // No structural changes are made, so we do not call Save on mend.

        // Convert pages 42 and 43 to PNG using PdfConverter
        PdfConverter converter = new PdfConverter();
        converter.BindPdf(inputPdf);

        // Set the page range we are interested in
        converter.StartPage = 42;
        converter.EndPage   = 43;
        // Optional: set resolution (dots per inch)
        converter.Resolution = new Resolution(150);

        // Prepare the conversion
        converter.DoConvert();

        // Export each page as a PNG image
        int pageNumber = converter.StartPage;
        while (converter.HasNextImage())
        {
            string outPath = pageNumber == 42 ? outputPng42 : outputPng43;
            converter.GetNextImage(outPath, ImageFormat.Png);
            Console.WriteLine($"Page {pageNumber} saved as {outPath}");
            pageNumber++;
        }

        // Release resources
        converter.Close();
        mend.Close();
    }
}
