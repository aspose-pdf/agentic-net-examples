// Insert Two DICOM Images with Alt Text into PDF
//
// Demonstrates how to add two DICOM images as separate paragraphs on a single PDF page, assign
// distinct alternative text for accessibility, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // not strictly needed here but kept for completeness

class Program
{
    static void Main()
    {
        // Paths to the DICOM image files and the output PDF
        const string dicomPath1 = "image1.dcm";
        const string dicomPath2 = "image2.dcm";
        const string outputPdf  = "output.pdf";

        // Verify that the source images exist
        if (!File.Exists(dicomPath1) || !File.Exists(dicomPath2))
        {
            Console.Error.WriteLine("One or both DICOM image files were not found.");
            return;
        }

        // Create a new PDF document and add a single page
        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // ---------- First DICOM image ----------
            // Load the first DICOM file into an Image object
            Image img1 = new Image
            {
                ImageStream = new FileStream(dicomPath1, FileMode.Open, FileAccess.Read)
            };
            // Add the image as a separate paragraph
            page.Paragraphs.Add(img1);

            // Retrieve the underlying XImage resource (1‑based indexing)
            XImage xImg1 = page.Resources.Images[page.Resources.Images.Count];
            // Set alternative text for accessibility
            xImg1.TrySetAlternativeText("First DICOM image description", page);

            // ---------- Second DICOM image ----------
            Image img2 = new Image
            {
                ImageStream = new FileStream(dicomPath2, FileMode.Open, FileAccess.Read)
            };
            page.Paragraphs.Add(img2);

            XImage xImg2 = page.Resources.Images[page.Resources.Images.Count];
            xImg2.TrySetAlternativeText("Second DICOM image description", page);

            // Save the PDF document
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF with two DICOM images saved to '{outputPdf}'.");
    }
}