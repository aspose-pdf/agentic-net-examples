// Place Image on PDF Page Using ConcatenateMatrix and Do Operators
//
// Demonstrates how to add an image to a PDF page, translate its position with the ConcatenateMatrix
// operator, draw it using the Do operator, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string imagePath = "sample.jpg";
        const string outputPdf = "result.pdf";

        // Ensure the image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Create a new PDF document and add a blank page
        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Add the image to the page resources and obtain its name (e.g., "Im1")
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Resources.Images.Add returns the resource name as a string, not an XImage instance.
                imageName = page.Resources.Images.Add(imgStream);
            }

            // Define a translation matrix (move the image to (100, 200) points)
            // ConcatenateMatrix(a, b, c, d, e, f) corresponds to the PDF "cm" operator.
            // Here we use an identity matrix with translation components e=100, f=200.
            ConcatenateMatrix translate = new ConcatenateMatrix(1, 0, 0, 1, 100, 200);

            // The "Do" operator draws the image resource identified by its name.
            Do drawImage = new Do(imageName);

            // Insert the operators into the page content stream.
            // The order matters: first set the transformation, then draw the image.
            page.Contents.Add(translate);
            page.Contents.Add(drawImage);

            // Save the PDF. No SaveOptions needed for PDF output.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
