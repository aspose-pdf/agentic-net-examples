// Extract Text and Images from a Specific PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, extracting the plain text of page 4 to a .txt file,
// and saving any images on that page as JPEG files.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing.Imaging;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string textOutput = "page4.txt";
        const string imageOutputPrefix = "page4_image_";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Verify that page 4 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // ---------- Extract text from page 4 ----------
            TextAbsorber absorber = new TextAbsorber
            {
                // Pure text extraction (no formatting)
                ExtractionOptions = new TextExtractionOptions(TextExtractionOptions.TextFormattingMode.Pure)
            };
            // Apply absorber to the specific page
            doc.Pages[4].Accept(absorber);
            // Write the extracted text to a .txt file
            File.WriteAllText(textOutput, absorber.Text);
            Console.WriteLine($"Text from page 4 saved to '{textOutput}'.");

            // ---------- Extract images from page 4 ----------
            int imgIndex = 1;
            foreach (XImage img in doc.Pages[4].Resources.Images)
            {
                string imgPath = $"{imageOutputPrefix}{imgIndex}.jpg";
                // XImage.Save expects a Stream, not a file path.
                using (FileStream fs = File.Create(imgPath))
                {
                    img.Save(fs, ImageFormat.Jpeg);
                }
                Console.WriteLine($"Image {imgIndex} from page 4 saved to '{imgPath}'.");
                imgIndex++;
            }

            if (imgIndex == 1)
                Console.WriteLine("No images were found on page 4.");
        }
    }
}
