// Add and Rotate a Blank Page in PDF
//
// Opens an existing PDF, adds a blank page, rotates it 90 degrees clockwise, reads its width and
// height, and saves the page information to a text file.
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
        const string outputInfoPath = "RotatedBlankInfo.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Rotate the newly added page 90 degrees clockwise using the correct API
            newPage.Rotate = Rotation.on90;

            // Retrieve the page dimensions (in points)
            double width = newPage.PageInfo.Width;
            double height = newPage.PageInfo.Height;

            // Prepare the information text
            string info = $"Added page index: {newPage.Number}\r\n" +
                          $"Rotation: 90 degrees\r\n" +
                          $"Width: {width} pt\r\n" +
                          $"Height: {height} pt";

            // Write the information to a text file
            File.WriteAllText(outputInfoPath, info);
        }

        Console.WriteLine($"Rotated page info saved to '{outputInfoPath}'.");
    }
}
