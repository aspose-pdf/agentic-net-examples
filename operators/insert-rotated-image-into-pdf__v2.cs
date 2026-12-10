// Insert Rotated Image into PDF using GSave and ConcatenateMatrix
//
// Demonstrates how to save the graphics state, apply a rotation matrix, draw an image with the Do
// operator, and then restore the state before saving the PDF.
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
        const string inputPath  = "input.pdf";
        const string imagePath  = "picture.jpg";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Add the image to the page resources; the overload that accepts a Stream returns the image name (XObject name)
            string imgName;
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                imgName = page.Resources.Images.Add(imgStream);
            }

            // Save the current graphics state
            page.Contents.Add(new GSave());

            // Apply a rotation matrix (90° counter‑clockwise around the origin)
            // Matrix values: a=0, b=1, c=-1, d=0, e=0, f=0
            page.Contents.Add(new ConcatenateMatrix(0, 1, -1, 0, 0, 0));

            // Draw the image using the Do operator and the image name returned above
            page.Contents.Add(new Do(imgName));

            // Restore the graphics state to balance GSave
            page.Contents.Add(new GRestore());

            // Save the modified PDF (PDF format, no SaveOptions needed)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
