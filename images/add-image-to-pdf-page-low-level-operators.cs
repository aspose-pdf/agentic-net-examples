// Add Image to PDF Page Using Low‑Level Operators
//
// Demonstrates loading a PDF, ensuring page 15 exists, adding an image to the page's resources, and
// drawing it with low‑level graphics operators (GSave, ConcatenateMatrix, Do, GRestore). The
// modified document is then saved.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";
        const string imgPath   = "image.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        if (!File.Exists(imgPath))
        {
            Console.Error.WriteLine($"Image not found: {imgPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document has at least 15 pages (1‑based indexing).
            while (doc.Pages.Count < 15)
                doc.Pages.Add();

            // Get page 15.
            Page page = doc.Pages[15];

            // Add the image to the page's resources and obtain its name.
            string imgName;
            using (FileStream imgStream = File.OpenRead(imgPath))
            {
                imgName = page.Resources.Images.Add(imgStream);
            }

            // Define a transformation matrix to position and scale the image.
            // Example: place the image at (100, 200) with a width of 300 and height of 150.
            double x      = 100; // lower‑left X coordinate
            double y      = 200; // lower‑left Y coordinate
            double width  = 300;
            double height = 150;

            // Scale factors based on the image's original dimensions.
            XImage imgRes = page.Resources.Images[imgName];
            double origW = imgRes.Width;
            double origH = imgRes.Height;
            double scaleX = width  / origW;
            double scaleY = height / origH;

            // Build the content stream using low‑level operators.
            // GSave – save graphics state.
            // ConcatenateMatrix – apply scaling and translation.
            // Do – draw the image.
            // GRestore – restore graphics state.
            page.Contents.Add(new GSave());

            // Create a matrix that combines scaling and translation.
            var matrix = new Aspose.Pdf.Matrix(new double[] { scaleX, 0, 0, scaleY, x, y });
            page.Contents.Add(new ConcatenateMatrix(matrix));

            page.Contents.Add(new Do(imgName));
            page.Contents.Add(new GRestore());

            // Save the modified PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image added to page 15 and saved as '{outputPdf}'.");
    }
}
