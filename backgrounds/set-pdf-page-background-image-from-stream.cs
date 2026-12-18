// Add Image Background to PDF Using Stream
//
// Demonstrates loading an image as a stream, creating an ImageStamp marked as background, applying
// it to each page of a PDF, and keeping the stream open until after the document is saved.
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
        const string imagePath = "background.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Background image not found: {imagePath}");
            return;
        }

        // Open the image file as a stream and keep it open until after the PDF is saved
        FileStream imgStream = null;
        try
        {
            imgStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);

            // Load the PDF document inside a using block for deterministic disposal
            using (var doc = new Document(inputPdf))
            {
                // Create an ImageStamp from the open stream. The stamp can be placed as a background.
                var bgStamp = new ImageStamp(imgStream)
                {
                    // Mark the stamp as a background so it is rendered behind existing page content.
                    Background = true,
                    // Preserve the original image resolution; we will size it to each page later.
                    // Width/Height will be set per page inside the loop.
                };

                // Apply the background image to each page.
                foreach (Page page in doc.Pages)
                {
                    // Size the stamp to match the page dimensions.
                    bgStamp.Width = page.PageInfo.Width;
                    bgStamp.Height = page.PageInfo.Height;
                    page.AddStamp(bgStamp);
                }

                // Save the modified PDF while the image stream is still open.
                doc.Save(outputPdf);
            }
        }
        finally
        {
            // Close the image stream after the document has been saved
            imgStream?.Dispose();
        }

        Console.WriteLine($"PDF saved with background image to '{outputPdf}'.");
    }
}
