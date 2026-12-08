using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string logoImagePath = "logo.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(logoImagePath))
        {
            Console.Error.WriteLine($"Logo image not found: {logoImagePath}");
            return;
        }

        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document does not contain a second page.");
                return;
            }

            Page page = doc.Pages[2];

            // Create a FloatingBox with the required dimensions (Width=300, Height=400)
            FloatingBox floatingBox = new FloatingBox(300f, 400f);

            // Load the image into an Aspose.Pdf.Drawing.Image and assign it as the background
            using (FileStream imgStream = File.OpenRead(logoImagePath))
            {
                Image bgImage = new Image { ImageStream = imgStream };
                floatingBox.BackgroundImage = bgImage;
            }

            // Optional: give the box a visible border
            floatingBox.Border = new BorderInfo(BorderSide.All, 1f, Color.Black);

            // Add the FloatingBox to the page's content (paragraphs collection)
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"FloatingBox added and saved to '{outputPdfPath}'.");
    }
}
