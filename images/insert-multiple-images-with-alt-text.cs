// Insert Multiple Images with Alt Text into PDF
//
// Demonstrates adding two images in separate paragraphs to a PDF and assigning distinct alternative
// text for accessibility using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";
        const string imgPath1   = "image1.jpg";
        const string imgPath2   = "image2.jpg";

        // Ensure input images exist
        if (!File.Exists(imgPath1) || !File.Exists(imgPath2))
        {
            Console.Error.WriteLine("One or both image files not found.");
            return;
        }

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // ---------- First image ----------
            // Add image to the page resources (required for alt text)
            string imgResName1;
            using (FileStream resStream1 = File.OpenRead(imgPath1))
            {
                imgResName1 = page.Resources.Images.Add(resStream1);
            }
            // Retrieve the XImage object from the resources collection
            XImage xImg1 = page.Resources.Images[imgResName1];

            // Add the visual image to the page content inside its own paragraph
            using (FileStream imgStream1 = File.OpenRead(imgPath1))
            {
                Image pdfImg1 = new Image
                {
                    ImageStream = imgStream1
                };
                // Each image is placed in a separate paragraph
                page.Paragraphs.Add(pdfImg1);
            }
            // Set distinct alternative text for accessibility
            xImg1.TrySetAlternativeText("Description of the first image", page);

            // ---------- Second image ----------
            string imgResName2;
            using (FileStream resStream2 = File.OpenRead(imgPath2))
            {
                imgResName2 = page.Resources.Images.Add(resStream2);
            }
            XImage xImg2 = page.Resources.Images[imgResName2];

            using (FileStream imgStream2 = File.OpenRead(imgPath2))
            {
                Image pdfImg2 = new Image
                {
                    ImageStream = imgStream2
                };
                page.Paragraphs.Add(pdfImg2);
            }
            xImg2.TrySetAlternativeText("Description of the second image", page);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
