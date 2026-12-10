// Add DICOM Image to PDF with Alt Text
//
// Demonstrates loading an existing PDF, adding a new page, embedding a DICOM image using
// Aspose.Pdf.Image with FileType Dicom, setting alternative text for the image, and saving the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string dicomImagePath = "image.dcm";
        const string altText = "DICOM image description";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(dicomImagePath))
        {
            Console.Error.WriteLine($"DICOM image not found: {dicomImagePath}");
            return;
        }

        // Open a stream for the DICOM image – it must stay open until the PDF is saved
        using (FileStream dicomStream = new FileStream(dicomImagePath, FileMode.Open, FileAccess.Read))
        {
            // Load the existing PDF document
            using (Document doc = new Document(inputPdfPath))
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create an Image object for the DICOM file using the parameter‑less constructor
                Image pdfImage = new Image
                {
                    ImageStream = dicomStream,
                    FileType = ImageFileType.Dicom
                };

                // Add the image to the page's content
                newPage.Paragraphs.Add(pdfImage);

                // Set alternative (alt) text for the embedded image resource
                // The image becomes part of the page resources after it is added to Paragraphs
                foreach (XImage xImg in newPage.Resources.Images)
                {
                    // TrySetAlternativeText requires the page reference
                    xImg.TrySetAlternativeText(altText, newPage);
                }

                // Save the modified PDF
                doc.Save(outputPdfPath);
            }
        }

        Console.WriteLine($"PDF saved with DICOM image: {outputPdfPath}");
    }
}
