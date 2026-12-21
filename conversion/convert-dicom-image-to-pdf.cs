// Convert DICOM Image to PDF
//
// Demonstrates loading a DICOM file as an Aspose.Pdf.Image, setting its FileType to Dicom, placing
// it on a PDF page, and saving the result as a PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class DicomToPdf
{
    static void Main()
    {
        const string dicomPath = "image.dcm";
        const string outputPdf = "output.pdf";

        if (!File.Exists(dicomPath))
        {
            Console.Error.WriteLine($"DICOM file not found: {dicomPath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document pdfDoc = new Document())
        {
            // Add a single page to the document
            Page page = pdfDoc.Pages.Add();

            // Create an Aspose.Pdf.Image and specify the source file type as DICOM
            Aspose.Pdf.Image dicomImage = new Aspose.Pdf.Image
            {
                File = dicomPath,
                FileType = ImageFileType.Dicom
            };

            // Optionally scale the image to fit the page dimensions
            dicomImage.FixWidth = page.PageInfo.Width;
            dicomImage.FixHeight = page.PageInfo.Height;

            // Add the image to the page's content
            page.Paragraphs.Add(dicomImage);

            // Save the document as PDF (default format)
            pdfDoc.Save(outputPdf);
        }

        Console.WriteLine($"DICOM image successfully converted to PDF: {outputPdf}");
    }
}