// Insert Rotated Image into PDF using Graphics Operators
//
// Demonstrates adding an image to an existing PDF page, rotating it with a transformation matrix,
// and correctly managing graphics state using GSave and GRestore operators.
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
        const string inputPdfPath = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the existing PDF.
        using (Document doc = new Document(inputPdfPath))
        {
            // Use the first page; create one if the document is empty.
            Page page = doc.Pages.Count > 0 ? doc.Pages[1] : doc.Pages.Add();

            // Add the image to the page resources and obtain its resource name.
            string imgName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imgName = page.Resources.Images.Add(imgStream); // Returns the XObject name (e.g., "Im1")
            }

            // Prepare graphics operators.
            GSave gsave = new GSave();

            double angle = 45.0 * Math.PI / 180.0;
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            // Rotation matrix: [cos  sin  -sin  cos  0  0]
            ConcatenateMatrix rotate = new ConcatenateMatrix(cos, sin, -sin, cos, 0, 0);

            Do drawImage = new Do(imgName);
            GRestore grestore = new GRestore();

            // Insert the operators into the page content stream in the correct order.
            page.Contents.Add(gsave);
            page.Contents.Add(rotate);
            page.Contents.Add(drawImage);
            page.Contents.Add(grestore);

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Rotated image inserted and saved to '{outputPdfPath}'.");
    }
}
