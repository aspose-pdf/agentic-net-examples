// Apply Image Stamp to Last Page of PDF
//
// Shows how to retrieve the total page count with PdfFileInfo and add an ImageStamp only to the
// last page of a PDF document before saving it.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampPath = "stamp.png";
        const string outputPath = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Use PdfFileInfo to obtain the total number of pages (NumberOfPages is the correct property)
        PdfFileInfo fileInfo = new PdfFileInfo(inputPath);
        int lastPageNumber = fileInfo.NumberOfPages; // 1‑based page index
        fileInfo.Close();

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPath))
        {
            // Configure the image stamp
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                Background = false,
                Opacity = 0.5,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Apply the stamp only to the last page
            pdfDoc.Pages[lastPageNumber].AddStamp(imgStamp);

            // Save the modified PDF
            pdfDoc.Save(outputPath);
        }
    }
}
