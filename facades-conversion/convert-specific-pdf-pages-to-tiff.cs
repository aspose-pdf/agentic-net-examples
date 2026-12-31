// Convert Specific PDF Pages to TIFF with Font Substitution
//
// Shows how to add a custom font substitution rule, bind a PDF document, and convert pages 4 and 5
// into separate TIFF images using PdfConverter.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputFolder = "TiffPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        // Add a custom font substitution rule (replace "MyCustomFont" with "Arial")
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("MyCustomFont", "Arial"));

        // Load the PDF document once
        Document pdfDoc = new Document(inputPdf);

        // Convert pages 4 and 5 to separate TIFF images
        for (int pageNumber = 4; pageNumber <= 5; pageNumber++)
        {
            using (PdfConverter converter = new PdfConverter())
            {
                // Bind the PDF document
                converter.BindPdf(pdfDoc);

                // Define the page range (single page)
                converter.StartPage = pageNumber;
                converter.EndPage   = pageNumber;

                // Set desired resolution (e.g., 300 DPI)
                converter.Resolution = new Resolution(300);

                // Prepare conversion
                converter.DoConvert();

                // Save the current page as a TIFF file
                string outputPath = Path.Combine(outputFolder, $"Page_{pageNumber}.tiff");
                converter.SaveAsTIFF(outputPath);

                Console.WriteLine($"Saved page {pageNumber} as TIFF to '{outputPath}'.");
            }
        }
    }
}
