// Add Image with Alt Text to PDF and Export Text to Markdown
//
// The example loads an existing PDF, adds a new page, embeds a regular image with alternative text
// for accessibility, saves the PDF, and extracts all text to a Markdown file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdfPath = "output.pdf";
        const string markdownPath = "output.md";

        // Ensure source files exist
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

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Add a new blank page (pages are 1‑based)
            Page newPage = doc.Pages.Add();

            // ------------------------------------------------------------
            // 1. Embed the image into the page resources and obtain XImage
            // ------------------------------------------------------------
            string imgName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Add returns the name (key) of the newly added image in the collection
                imgName = newPage.Resources.Images.Add(imgStream);
            }
            // Retrieve the XImage instance using the name returned above
            XImage xImg = newPage.Resources.Images[imgName];

            // ------------------------------------------------------------
            // 2. Place the image on the page as a paragraph (Aspose.Pdf.Image)
            // ------------------------------------------------------------
            Image pdfImg = new Image();
            // The Image paragraph needs its own stream (the previous stream was closed)
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                pdfImg.ImageStream = imgStream;
                // Optional sizing – you can set FixWidth/FixHeight or ImageScale here
                // pdfImg.FixWidth = 200; pdfImg.FixHeight = 150;
                newPage.Paragraphs.Add(pdfImg);
            }

            // ------------------------------------------------------------
            // 3. Set alternative (alt) text for accessibility / tagging
            // ------------------------------------------------------------
            // TrySetAlternativeText works for both tagged and untagged PDFs
            xImg.TrySetAlternativeText("Sample image description", newPage);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Extract all text from the PDF (including the newly added page)
            TextAbsorber absorber = new TextAbsorber();
            doc.Pages.Accept(absorber);
            string extractedText = absorber.Text ?? string.Empty;

            // Write the extracted text to a Markdown file
            File.WriteAllText(markdownPath, extractedText);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
        Console.WriteLine($"Markdown extracted to '{markdownPath}'.");
    }
}
