// Create PDF with DICOM Image and Alt Text
//
// Shows how to generate a PDF, add a page, insert a DICOM image from a stream, assign alternative
// text for accessibility, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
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

        // Create a new PDF document and ensure proper disposal
        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Load the DICOM image from a stream. Keep the stream open until the document is saved.
            FileStream imgStream = File.OpenRead(dicomPath);
            Image img = new Image
            {
                ImageStream = imgStream,
                // Example: fit the image width to the page margins while preserving aspect ratio
                FixWidth = page.PageInfo.Width - page.PageInfo.Margin.Left - page.PageInfo.Margin.Right
            };
            page.Paragraphs.Add(img);

            // Set alternative text for all images on the page (accessibility)
            foreach (XImage xImg in page.Resources.Images)
            {
                xImg.TrySetAlternativeText("DICOM medical image", page);
            }

            // Save the PDF
            doc.Save(outputPdf);

            // Dispose the image stream after the PDF has been written
            imgStream.Dispose();
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
