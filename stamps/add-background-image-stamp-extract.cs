// Add Background Image Stamp and Extract It from a PDF
//
// Demonstrates how to place an image stamp behind page content on a specific PDF page, save the
// document, then reload it to locate the stamp annotation and extract the original stamp image.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string stampedPdfPath = "stamped.pdf";
        const string extractedImagePath = "extracted_stamp.png";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // -------------------------------------------------
        // Add an ImageStamp (core API) to page 2 with Background = true
        // -------------------------------------------------
        // Load the source PDF using the core Document class
        Document doc = new Document(inputPdfPath);

        // Ensure the document has at least two pages
        if (doc.Pages.Count < 2)
        {
            Console.Error.WriteLine("The input PDF must contain at least two pages.");
            return;
        }

        // Create an ImageStamp from the provided image file
        ImageStamp imgStamp = new ImageStamp(stampImagePath)
        {
            Background = true // place the stamp behind existing page content
        };

        // Add the stamp to page 2
        doc.Pages[2].AddStamp(imgStamp);

        // Save the stamped PDF
        doc.Save(stampedPdfPath);

        // -------------------------------------------------
        // Extract the stamp image from the stamped PDF
        // -------------------------------------------------
        // Reload the stamped PDF
        Document stampedDoc = new Document(stampedPdfPath);
        Page stampedPage = stampedDoc.Pages[2];

        // Look for a StampAnnotation on the page – this is how the core API stores stamps
        StampAnnotation stampAnnot = null;
        foreach (var annotation in stampedPage.Annotations)
        {
            if (annotation is StampAnnotation sa)
            {
                stampAnnot = sa;
                break;
            }
        }

        // The Image property of StampAnnotation is a Stream containing the stamp image.
        if (stampAnnot?.Image != null)
        {
            using (FileStream outStream = new FileStream(extractedImagePath, FileMode.Create, FileAccess.Write))
            {
                stampAnnot.Image.CopyTo(outStream);
            }
            Console.WriteLine($"Extracted stamp image saved to '{extractedImagePath}'.");
        }
        else
        {
            Console.WriteLine("No stamp image found on page 2.");
        }
    }
}
