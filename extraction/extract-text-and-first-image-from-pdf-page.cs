// Extract Text and First Image from PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting plain text from the first page, and saving
// the first image on that page as a JPEG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";
        const string txtOutput  = "page1.txt";
        const string imgOutput  = "image1.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // ---------- Extract text from page 1 ----------
            TextAbsorber absorber = new TextAbsorber();
            absorber.ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure);
            // Apply absorber to the first page (1‑based indexing)
            doc.Pages[1].Accept(absorber);
            // Save extracted text to a .txt file
            File.WriteAllText(txtOutput, absorber.Text);
            Console.WriteLine($"Text from page 1 saved to '{txtOutput}'.");

            // ---------- Extract the first image from page 1 ----------
            Page firstPage = doc.Pages[1];
            XImage firstImage = null;

            // Iterate over the image collection (not a dictionary)
            foreach (XImage img in firstPage.Resources.Images)
            {
                firstImage = img;
                break; // we only need the first image
            }

            if (firstImage != null)
            {
                // XImage.Save expects a Stream, not a file path.
                using (FileStream fs = File.Create(imgOutput))
                {
                    firstImage.Save(fs);
                }
                Console.WriteLine($"First image saved to '{imgOutput}'.");
            }
            else
            {
                Console.WriteLine("No images found on page 1.");
            }
        }
    }
}
