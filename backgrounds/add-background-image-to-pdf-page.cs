// Add Background Image to New PDF Page
//
// Shows how to append a blank page to an existing PDF, assign a background image (via file path or
// stream), and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string bgImagePath = "background.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(bgImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {bgImagePath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create an Image object for the page background
            Image bgImg = new Image();
            // You can assign the image via a file path
            bgImg.File = bgImagePath;
            // Or, if you prefer a stream, uncomment the following lines:
            // using (FileStream imgStream = File.OpenRead(bgImagePath))
            // {
            //     bgImg.ImageStream = imgStream;
            // }

            // Assign the background image to the new page
            newPage.BackgroundImage = bgImg;

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
