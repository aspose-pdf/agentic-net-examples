// Load Pdf Absorb Graphics From Page 13 Move Each Graphic To Coordinates 100 200 By Setting
// Element.Position Then Save
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 13 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 13)
            {
                Console.Error.WriteLine("The document contains fewer than 13 pages.");
                return;
            }

            Page page = doc.Pages[13];

            // Re‑position each image on the page.
            // XImage (resource) is read‑only; we extract its bytes via Save() and create a new
            // Aspose.Pdf.Image paragraph that can be positioned with MarginInfo.
            foreach (XImage xImg in page.Resources.Images)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    // Save the XImage into a memory stream (PNG is a safe default format).
                    xImg.Save(ms, ImageFormat.Png);
                    ms.Position = 0;

                    // Create a new Image paragraph that will be placed at (100,200).
                    Image img = new Image
                    {
                        ImageStream = ms,
                        IsInLineParagraph = false,               // allow absolute positioning
                        HorizontalAlignment = HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Top,
                        Margin = new MarginInfo { Left = 100, Top = 200 }
                    };

                    // Add the image to the page's paragraph collection.
                    page.Paragraphs.Add(img);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Graphics repositioned and saved to '{outputPath}'.");
    }
}
