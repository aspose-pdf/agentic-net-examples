// Create Multi-Page PDF with Images and Alt Text
//
// The example creates a three-page PDF, inserts the same image on each page, and assigns sequential
// alternative text for accessibility.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string imagePath = "sample.jpg";      // source image file
        const string outputPath = "three_page.pdf"; // result PDF

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add three pages, each with the same image but different alt text
            for (int i = 1; i <= 3; i++)
            {
                // Create a new page
                Page page = doc.Pages.Add();

                // Open the image stream – keep it open until the document is saved
                FileStream imgStream = File.OpenRead(imagePath);
                // Register the image in the page resources and obtain its name
                string imageName = page.Resources.Images.Add(imgStream);

                // Create an Image paragraph that references the stream
                Aspose.Pdf.Image img = new Aspose.Pdf.Image
                {
                    ImageStream = imgStream,
                    // Optional: set a fixed size (points). Adjust as needed.
                    FixWidth = 200,
                    FixHeight = 200,
                    // Center the image on the page – you can change alignment if required
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // Add the image to the page content
                page.Paragraphs.Add(img);

                // Set sequential alternative text for accessibility
                XImage xImg = page.Resources.Images[imageName];
                xImg.TrySetAlternativeText($"Image {i}", page);
            }

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created: {outputPath}");
    }
}
