// Add Pages, Rotate Second Page, and Get Size
//
// Demonstrates opening a PDF, adding three pages, rotating the second added page by 90°, retrieving
// its dimensions, and saving both the modified PDF and the size information to a text file.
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
        const string outputPdf = "output.pdf";
        const string sizeFile  = "RotatedSecondSize.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three new pages; capture the second added page
            doc.Pages.Add();                     // first added page
            Page secondAdded = doc.Pages.Add();  // second added page
            doc.Pages.Add();                     // third added page

            // Rotate the second added page by 90 degrees using the Rotation enum
            secondAdded.Rotate = Rotation.on90;

            // Retrieve its size (width and height)
            double width  = secondAdded.PageInfo.Width;
            double height = secondAdded.PageInfo.Height;

            // Write the size information to a text file
            string sizeInfo = $"Width: {width}, Height: {height}";
            File.WriteAllText(sizeFile, sizeInfo);

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine("PDF updated and size saved to " + sizeFile);
    }
}
