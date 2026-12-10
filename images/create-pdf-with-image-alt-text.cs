// Create PDF with Image and Alternative Text, Extract Alt Text
//
// Demonstrates how to embed an image in a PDF, assign alternative (alt) text to it, save the
// document, then read back the alt text from the PDF and write it to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "image.pdf";
        const string imgPath = "sample.jpg";
        const string outputText = "alt_text.txt";
        const string altText = "Sample image description";

        // Verify the image file exists
        if (!File.Exists(imgPath))
        {
            Console.Error.WriteLine($"Image not found: {imgPath}");
            return;
        }

        // Create a new PDF, add a page, embed the image and set its alternative text
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Add the image to the page resources
            using (FileStream imgStream = File.OpenRead(imgPath))
            {
                // Images.Add returns the resource name (string). Retrieve the XImage via the name.
                string imgName = page.Resources.Images.Add(imgStream);
                XImage img = page.Resources.Images[imgName];

                // Set alt text for the image (cross‑platform method)
                // TrySetAlternativeText returns a bool indicating success; we ignore the return value.
                img.TrySetAlternativeText(altText, page);
            }

            // Save the PDF
            doc.Save(pdfPath);
        }

        // Open the saved PDF, read back the alt text from each image, and write it to a text file
        using (Document doc = new Document(pdfPath))
        using (StreamWriter writer = new StreamWriter(outputText, false))
        {
            foreach (Page page in doc.Pages)
            {
                foreach (XImage img in page.Resources.Images)
                {
                    // Retrieve the alternative text using GetAlternativeText(page)
                    string readAlt = img.GetAlternativeText(page).FirstOrDefault() ?? string.Empty;
                    writer.WriteLine(readAlt);
                }
            }
        }

        Console.WriteLine($"PDF created at '{pdfPath}'. Alt text extracted to '{outputText}'.");
    }
}
