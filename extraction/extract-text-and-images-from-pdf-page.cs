// Extract Text and Images from PDF Page
//
// Demonstrates loading a PDF, extracting the text of page two using a TextAbsorber, and saving all
// images on that page as JPEG files.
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
        const string inputPath = "input.pdf";
        const string outputTextPath = "page2.txt";
        const string imagesOutputDir = "Page2Images";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory for images exists
        Directory.CreateDirectory(imagesOutputDir);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that the document has at least two pages (1‑based indexing)
                if (doc.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The document contains fewer than 2 pages.");
                    return;
                }

                // ----- Extract text from page 2 -----
                Page page2 = doc.Pages[2]; // 1‑based index
                TextAbsorber absorber = new TextAbsorber();
                page2.Accept(absorber);
                File.WriteAllText(outputTextPath, absorber.Text);

                // ----- Extract all images from page 2 -----
                int imageIndex = 1;
                foreach (XImage img in page2.Resources.Images)
                {
                    string imgPath = Path.Combine(imagesOutputDir, $"image_{imageIndex}.jpg");
                    // XImage.Save works with a Stream and a System.Drawing.Imaging.ImageFormat
                    using (FileStream fs = new FileStream(imgPath, FileMode.Create, FileAccess.Write))
                    {
                        img.Save(fs, ImageFormat.Jpeg);
                    }
                    imageIndex++;
                }
            }

            Console.WriteLine($"Text from page 2 saved to '{outputTextPath}'.");
            Console.WriteLine($"Images from page 2 saved to folder '{imagesOutputDir}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
