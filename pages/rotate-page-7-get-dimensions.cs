// Rotate Seventh PDF Page and Retrieve Its Dimensions
//
// The example loads a PDF, rotates page 7 by 90 degrees clockwise, then reads the page's width and
// height after rotation and writes them to a text file.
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
        const string outputTxt = "Rotated7Size.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the PDF has at least 7 pages (1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The PDF contains fewer than 7 pages.");
                return;
            }

            // Rotate page 7 by 90 degrees clockwise using the Rotation enum
            Page page7 = doc.Pages[7];
            page7.Rotate = Rotation.on90; // correct enum value

            // Retrieve dimensions after rotation
            double width = page7.PageInfo.Width;
            double height = page7.PageInfo.Height;

            // Write dimensions to text file
            string text = $"Page 7 dimensions after rotation:{Environment.NewLine}Width = {width}{Environment.NewLine}Height = {height}";
            File.WriteAllText(outputTxt, text);
        }

        Console.WriteLine($"Dimensions saved to {outputTxt}");
    }
}
