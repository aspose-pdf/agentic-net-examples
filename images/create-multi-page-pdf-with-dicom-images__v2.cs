// Create Multi-Page PDF with DICOM Images and Alt Text
//
// Demonstrates how to generate a three‑page PDF, place the same DICOM image on each page using
// ImageStamp, assign sequential alternative text for accessibility, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string dicomPath = "dicom_image.dcm";   // path to the DICOM image file
        const string outputPdf = "three_page_dicom.pdf";

        if (!File.Exists(dicomPath))
        {
            Console.Error.WriteLine($"DICOM image not found: {dicomPath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add three pages, each with the same DICOM image and a unique alt text
            for (int i = 1; i <= 3; i++)
            {
                // Add a blank page
                Page page = doc.Pages.Add();

                // Place the DICOM image on the page using ImageStamp
                ImageStamp imgStamp = new ImageStamp(dicomPath)
                {
                    // Stretch the image to fill the page (adjust as needed)
                    XIndent = 0,
                    YIndent = 0,
                    Width   = page.PageInfo.Width,
                    Height  = page.PageInfo.Height
                };
                page.AddStamp(imgStamp);

                // Set alternative text for the image resource (accessibility)
                // The image just added is the first (and only) entry in the collection
                foreach (XImage img in page.Resources.Images)
                {
                    img.TrySetAlternativeText($"DICOM Image {i}", page);
                    break; // only need to set it once per page
                }
            }

            // Save the resulting PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF created: {outputPdf}");
    }
}