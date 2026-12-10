// Embed DICOM Image with Alt Text into PDF
//
// Demonstrates how to create a PDF, embed a DICOM image, set alternative text for accessibility,
// and save the document to a specified folder using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the source DICOM image
        const string dicomPath = "image.dcm";

        // Destination folder and file name
        const string outputFolder = @"C:\ExportedPdfs";
        string outputPath = Path.Combine(outputFolder, "DICOM_Embedded.pdf");

        // Alternative text for accessibility
        const string altText = "CT scan of abdomen";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        if (!File.Exists(dicomPath))
        {
            Console.Error.WriteLine($"DICOM file not found: {dicomPath}");
            return;
        }

        // Create a new PDF document
        using (Document pdfDoc = new Document())
        {
            // Add a blank page to the document
            Page page = pdfDoc.Pages.Add();

            // Load the DICOM image and add it to the page resources
            using (FileStream imgStream = File.OpenRead(dicomPath))
            {
                // Images.Add returns the *name* of the added image (string), not an index.
                string imgName = page.Resources.Images.Add(imgStream);

                // Retrieve the XImage object using the returned name
                XImage xImg = page.Resources.Images[imgName];

                // Set alternative text for the image (accessibility)
                // The TrySetAlternativeText method requires the target Page as the second argument.
                xImg.TrySetAlternativeText(altText, page);
            }

            // Save the PDF to the specified folder
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"PDF successfully saved to: {outputPath}");
    }
}
