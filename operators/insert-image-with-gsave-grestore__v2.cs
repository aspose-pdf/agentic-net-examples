// Insert Image with GSave and GRestore Operators
//
// Shows how to add an image to a PDF page, encapsulating the drawing commands between GSave and
// GRestore operators and applying a transformation matrix before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // GSave, GRestore, ConcatenateMatrix, Do

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string imageFile = "logo.png";
        const string outputPdf = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf) || !File.Exists(imageFile))
        {
            Console.Error.WriteLine("Input PDF or image file not found.");
            return;
        }

        // Load the PDF inside a using block (lifecycle rule)
        using (Document doc = new Document(inputPdf))
        {
            // Access the first page (1‑based indexing rule)
            Page page = doc.Pages[1];

            // Add the image to the page resources and obtain its name/key
            string imgName;
            using (FileStream imgStream = File.OpenRead(imageFile))
            {
                imgName = page.Resources.Images.Add(imgStream);
            }

            // Define placement parameters for the image
            double imgWidth  = 200; // desired width
            double imgHeight = 100; // desired height
            double posX      = 100; // lower‑left X coordinate
            double posY      = 100; // lower‑left Y coordinate

            // Insert graphics state save, transformation, image draw, and restore
            page.Contents.Add(new GSave()); // Save current graphics state

            // Apply scaling and translation to position the image
            // Matrix: [a b c d e f] => [width 0 0 height x y]
            page.Contents.Add(new ConcatenateMatrix(imgWidth, 0, 0, imgHeight, posX, posY));

            // Draw the image using its resource name (correct operator class is Do, not DoOperator)
            page.Contents.Add(new Do(imgName));

            page.Contents.Add(new GRestore()); // Restore graphics state

            // Save the modified PDF (lifecycle rule)
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved with image and GSave/GRestore operators to '{outputPdf}'.");
    }
}
