// Add Image to PDF with Transformation Matrix
//
// Demonstrates loading an external image into a PDF, positioning and scaling it using a
// ConcatenateMatrix operator, drawing it with a Do operator, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";
        const string imagePath = "image.png";

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document())
        {
            // Add a blank page
            Aspose.Pdf.Page page = doc.Pages.Add();

            // Load the image into the page's resources and obtain its resource name
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Images.Add returns the resource name (e.g., "Im1")
                imageName = page.Resources.Images.Add(imgStream);
            }

            // Position and scale the image using a transformation matrix
            // Example: scale to 150x150 points and place at (100,200)
            double scaleX = 150;
            double scaleY = 150;
            double translateX = 100;
            double translateY = 200;

            // ConcatenateMatrix operator sets the current transformation matrix
            page.Contents.Add(new Aspose.Pdf.Operators.ConcatenateMatrix(
                scaleX, 0, 0, scaleY, translateX, translateY));

            // Do operator draws the image resource
            page.Contents.Add(new Aspose.Pdf.Operators.Do(imageName));

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
