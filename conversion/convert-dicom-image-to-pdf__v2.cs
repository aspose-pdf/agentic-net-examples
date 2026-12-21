// Convert DICOM Image to PDF from Stream
//
// Demonstrates loading a DICOM file via a FileStream, creating an Aspose.Pdf Image from the stream,
// and embedding it into a PDF document which is then saved.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string dicomPath = "input.dcm";   // path to the DICOM file
        const string outputPdf = "output.pdf";  // resulting PDF file

        if (!File.Exists(dicomPath))
        {
            Console.Error.WriteLine($"DICOM file not found: {dicomPath}");
            return;
        }

        // Open the DICOM file as a stream and keep it open until the document is saved
        using (FileStream dicomStream = File.OpenRead(dicomPath))
        using (Document pdfDoc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = pdfDoc.Pages.Add();

            // Load the image from the stream. No ImageInfo assignment is required –
            // Aspose.Pdf will detect the DICOM format from the stream automatically.
            Image dicomImage = new Image
            {
                ImageStream = dicomStream,
                // Optionally scale the image to fit the page
                FixWidth = page.PageInfo.Width,
                FixHeight = page.PageInfo.Height
            };

            // Add the image to the page's paragraphs collection
            page.Paragraphs.Add(dicomImage);

            // Save the PDF
            pdfDoc.Save(outputPdf);
        }

        Console.WriteLine($"DICOM image converted to PDF: {outputPdf}");
    }
}
