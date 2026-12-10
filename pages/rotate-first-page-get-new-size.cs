// Rotate First PDF Page and Retrieve New Dimensions
//
// The example loads a PDF, rotates the first page by 90°, calculates the resulting page width and
// height, and writes these dimensions to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "RotatedSize.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Rotate the first page 90 degrees clockwise
            Page page = doc.Pages[1];               // 1‑based indexing
            page.Rotate = Rotation.on90;            // correct enum value

            // Original dimensions (in points)
            double width = page.PageInfo.Width;
            double height = page.PageInfo.Height;

            // After a 90° or 270° rotation the width/height are swapped
            bool swapped = page.Rotate == Rotation.on90 || page.Rotate == Rotation.on270;
            double rotatedWidth  = swapped ? height : width;
            double rotatedHeight = swapped ? width  : height;

            // Write the new dimensions to a text file
            string result = $"Rotated page size: Width = {rotatedWidth} pt, Height = {rotatedHeight} pt";
            File.WriteAllText(outputPath, result);
        }

        Console.WriteLine($"Rotated size written to '{outputPath}'.");
    }
}
