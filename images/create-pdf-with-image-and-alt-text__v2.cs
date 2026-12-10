// Create PDF with Image and Alt Text
//
// Shows how to generate a PDF, embed a JPEG image, assign alternative (alt) text for accessibility,
// and save the file to a specific folder using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for XImage
using Aspose.Pdf.Annotations; // not needed here but kept for completeness

class Program
{
    // Paths – adjust as needed
    private const string imagePath = @"C:\Images\sample.jpg";
    private const string outputFolder = @"C:\ExportedPdfs";
    // Path.Combine is evaluated at runtime, therefore it cannot be a const.
    private static readonly string outputFile = Path.Combine(outputFolder, "DocumentWithImage.pdf");

    static void Main()
    {
        // Verify input image exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Embed the image on the page
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Image object that references the stream
                Aspose.Pdf.Image pdfImage = new Aspose.Pdf.Image
                {
                    ImageStream = imgStream
                };
                page.Paragraphs.Add(pdfImage);
            }

            // Set alternative (alt) text for all images on the page
            foreach (XImage img in page.Resources.Images)
            {
                // The method requires the page reference
                img.TrySetAlternativeText("Sample image description", page);
            }

            // Save the PDF to the specified folder
            doc.Save(outputFile);
        }

        Console.WriteLine($"PDF created and saved to: {outputFile}");
    }
}
