// Create Multi-Page PDF with DICOM Images and Alt Text
//
// Demonstrates how to generate a three‑page PDF, place a DICOM image on each page, and assign a
// unique alternative text to each image using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string dicomImagePath = "image.dcm";
        const string outputPdfPath  = "three_page_dicom.pdf";

        // Verify the DICOM image exists
        if (!File.Exists(dicomImagePath))
        {
            Console.Error.WriteLine($"DICOM image not found: {dicomImagePath}");
            return;
        }

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Create three pages, each with the DICOM image and a unique alt text
            for (int pageIndex = 1; pageIndex <= 3; pageIndex++)
            {
                // Add a new page
                Page page = doc.Pages.Add();

                // Add the DICOM image to the page
                using (FileStream imgStream = File.OpenRead(dicomImagePath))
                {
                    Image img = new Image { ImageStream = imgStream };
                    page.Paragraphs.Add(img);
                }

                // Define a unique alternative text for this page's image
                string altText = $"DICOM image on page {pageIndex}";

                // Set the alternative text on the image resource
                foreach (XImage xImg in page.Resources.Images)
                {
                    // TrySetAlternativeText is the correct method for assigning alt text
                    xImg.TrySetAlternativeText(altText, page);
                }
            }

            // Save the resulting PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF created successfully: {outputPdfPath}");
    }
}