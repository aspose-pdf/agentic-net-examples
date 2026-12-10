// Add DICOM Image to PDF with Alt Text and Generate Markdown
//
// This example loads an existing PDF, adds a new page, embeds a DICOM image onto that page, sets
// alternative text for accessibility, saves the modified PDF, and creates a markdown summary of the
// operation.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";      // existing PDF
        const string outputPdfPath  = "output.pdf";     // PDF with added page
        const string dicomImagePath = "image.dcm";      // DICOM image file
        const string markdownPath   = "output.md";      // markdown output
        const string altText        = "DICOM image of patient scan";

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

        // Load the existing PDF
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Add a new blank page at the end
            Page newPage = pdfDoc.Pages.Add();

            // Embed the DICOM image onto the new page
            using (FileStream imgStream = File.OpenRead(dicomImagePath))
            {
                // The Image class adds the image to the page resources automatically
                Image img = new Image
                {
                    ImageStream = imgStream,
                    // Optional: scale the image to fit the page
                    // Width = newPage.PageInfo.Width,
                    // Height = newPage.PageInfo.Height
                };
                newPage.Paragraphs.Add(img);
            }

            // Set alternative text for all images on the new page
            foreach (XImage img in newPage.Resources.Images)
            {
                // TrySetAlternativeText links the alt text to the image resource
                img.TrySetAlternativeText(altText, newPage);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        // Write a simple markdown file describing the operation
        string markdownContent = $"# PDF Modification\n\n" +
                                 $"* Input PDF: `{Path.GetFileName(inputPdfPath)}`\n" +
                                 $"* Output PDF: `{Path.GetFileName(outputPdfPath)}`\n" +
                                 $"* Added page with DICOM image: `{Path.GetFileName(dicomImagePath)}`\n" +
                                 $"* Alt text set to: \"{altText}\"\n";

        File.WriteAllText(markdownPath, markdownContent);
        Console.WriteLine($"PDF saved to '{outputPdfPath}' and markdown written to '{markdownPath}'.");
    }
}