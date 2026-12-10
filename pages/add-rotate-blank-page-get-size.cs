// Add and Rotate a Blank Page in PDF and Get Its Size
//
// Demonstrates loading an existing PDF, adding a blank page, rotating it 90°, retrieving the page
// dimensions, and writing the size information to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the existing PDF file
        const string inputPdf = "input.pdf";

        // Ensure the input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF, add a blank page, rotate it, and retrieve its size
        using (Document doc = new Document(inputPdf))
        {
            // Add a new blank page at the end of the document
            Page blankPage = doc.Pages.Add();

            // Rotate the newly added page by 90 degrees clockwise
            // Use the Rotation enum (Rotation.on90) – the old RotationAngle enum no longer exists.
            blankPage.Rotate = Rotation.on90;

            // Retrieve the page size (width and height in points)
            double width = blankPage.PageInfo.Width;
            double height = blankPage.PageInfo.Height;

            // Save the size information to a text file
            string sizeInfo = $"Width: {width} pt{Environment.NewLine}Height: {height} pt";
            File.WriteAllText("RotatedBlankSize.txt", sizeInfo);

            // Optionally, save the modified PDF (overwrites the original or specify a new path)
            doc.Save("output.pdf");
        }

        Console.WriteLine("Blank page added, rotated, and size saved to RotatedBlankSize.txt.");
    }
}
