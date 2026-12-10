// Add Scaled Image to PDF Page Preserving Aspect Ratio
//
// Demonstrates loading a PDF, calculating scaled dimensions to keep an image's aspect ratio,
// centering the image on the page, and saving the modified document using Aspose.Pdf.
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
        const string imagePath = "image.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Use 1‑based indexing to get the first page
            Page page = pdfDoc.Pages[1];

            // Add the image to the page resources and obtain its resource name
            string imgName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imgName = page.Resources.Images.Add(imgStream);
            }

            // Retrieve the XImage object from the resources to read its dimensions
            XImage img = page.Resources.Images[imgName];

            // Original dimensions of the page (points)
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // Original dimensions of the image (points)
            double imgWidth = img.Width;
            double imgHeight = img.Height;

            // Compute scaling factor to fit the image within the page while preserving aspect ratio
            double widthScale = pageWidth / imgWidth;
            double heightScale = pageHeight / imgHeight;
            double scale = Math.Min(widthScale, heightScale) * 0.9; // 90% of the available size

            // Scaled dimensions
            double scaledWidth = imgWidth * scale;
            double scaledHeight = imgHeight * scale;

            // Center the image on the page
            double llx = (pageWidth - scaledWidth) / 2; // lower‑left X
            double lly = (pageHeight - scaledHeight) / 2; // lower‑left Y
            double urx = llx + scaledWidth;               // upper‑right X
            double ury = lly + scaledHeight;              // upper‑right Y

            // Create a rectangle for the image placement
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);

            // Add the image to the page using the resource name and rectangle
            page.AddImage(imgName, rect);

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added and PDF saved to '{outputPdfPath}'.");
    }
}
