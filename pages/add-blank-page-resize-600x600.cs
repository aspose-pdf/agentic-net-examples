// Add Blank Page and Resize to 600×600 Points
//
// Shows how to load a PDF, add a new blank page, read its default dimensions, set the page size to
// 600 by 600 points, and save the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new blank page at the end of the document
            Page newPage = doc.Pages.Add();

            // Retrieve the default page size (width and height in points)
            double defaultWidth = newPage.PageInfo.Width;
            double defaultHeight = newPage.PageInfo.Height;
            Console.WriteLine($"Default page size: {defaultWidth} x {defaultHeight} points");

            // Change the page size to 600 by 600 points
            newPage.PageInfo.Width = 600;
            newPage.PageInfo.Height = 600;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}