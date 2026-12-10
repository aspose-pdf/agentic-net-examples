// Add DICOM Image to PDF Page with Alt Text
//
// Demonstrates inserting a DICOM image onto the fifth page of an existing PDF, setting alternative
// text for accessibility, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string dicomImagePath = "image.dcm";
        const string outputPdfPath = "output.pdf";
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

        // Open the existing PDF
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least five pages
            while (doc.Pages.Count < 5)
                doc.Pages.Add();

            // Open the DICOM image stream – keep it open until the document is saved
            FileStream imgStream = new FileStream(dicomImagePath, FileMode.Open, FileAccess.Read);

            // Create an Aspose.Pdf.Image and assign the stream via ImageStream
            Image dicomImg = new Image
            {
                ImageStream = imgStream
                // Optional sizing can be set here, e.g. FixWidth, FixHeight, IsApplyResolution, etc.
            };

            // Add the image to page five
            Page pageFive = doc.Pages[5];
            pageFive.Paragraphs.Add(dicomImg);

            // Retrieve the XImage that was just added (last in the collection)
            XImage xImg = pageFive.Resources.Images[pageFive.Resources.Images.Count];

            // Set alternative (alt) text for accessibility
            xImg.TrySetAlternativeText(altText, pageFive);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Dispose the image stream after the document has been saved
            imgStream.Dispose();
        }

        Console.WriteLine($"DICOM image added to page 5 and saved as '{outputPdfPath}'.");
    }
}
