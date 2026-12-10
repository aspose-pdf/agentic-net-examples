// Add Image to PDF Using Low-Level Graphics Operators
//
// Demonstrates loading a PDF, inserting an image with low‑level PDF graphics operators (GSave,
// ConcatenateMatrix, Do, GRestore), and saving the result using Aspose.Pdf.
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
        const string inputPdfPath = "input.pdf";
        const string imagePath = "logo.png";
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Work with the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Add the image to the page's resources and obtain its name (e.g., "Im1")
            string imageName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imageName = page.Resources.Images.Add(imgStream);
            }

            // Low‑level PDF graphics operators:
            // 1. Save the graphics state
            GSave gsave = new GSave();

            // 2. Apply a transformation matrix to position the image.
            //    Here we place the image at (100,200) with no scaling/rotation.
            ConcatenateMatrix cm = new ConcatenateMatrix(1, 0, 0, 1, 100, 200);

            // 3. Paint the image using the Do operator with the image name.
            Do doImage = new Do(imageName);

            // 4. Restore the graphics state
            GRestore grestore = new GRestore();

            // Insert the operators into the page content stream in order
            page.Contents.Add(gsave);
            page.Contents.Add(cm);
            page.Contents.Add(doImage);
            page.Contents.Add(grestore);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image added and saved to '{outputPdfPath}'.");
    }
}
