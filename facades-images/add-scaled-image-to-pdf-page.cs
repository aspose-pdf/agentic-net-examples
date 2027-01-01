// Add Image to Specific PDF Page Using PdfFileMend
//
// Loads a PDF, binds it to PdfFileMend, adds an image to page 4 with scaled width and height, and
// saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "image.jpg";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Load the source PDF and bind it to PdfFileMend
            using (Document doc = new Document(inputPdf))
            {
                PdfFileMend mend = new PdfFileMend();
                mend.BindPdf(doc);

                // Define image placement (coordinates are in points, origin at bottom‑left)
                float x = 100f;      // distance from left edge
                float y = 500f;      // distance from bottom edge
                float width = 200f;  // scaled width of the image
                float height = 150f; // scaled height of the image

                // Add the image to page 4 using the overload that accepts an int[] of page numbers
                mend.AddImage(imagePath, new int[] { 4 }, x, y, width, height);

                // Save the modified PDF to the output file
                mend.Save(outputPdf);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
