// Resize Page 7 of a PDF to 500x700 Points
//
// Demonstrates how to load a PDF with Aspose.Pdf, verify the presence of a specific page, change
// its size using the PageInfo object, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sized7.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        var document = new Document(inputPath);

        // Ensure the document has at least 7 pages
        if (document.Pages.Count < 7)
        {
            Console.Error.WriteLine("The PDF does not contain page 7.");
            return;
        }

        // Resize page 7 to 500x700 points using the PageInfo object
        var page7 = document.Pages[7];
        page7.PageInfo.Width = 500;   // width in points
        page7.PageInfo.Height = 700;  // height in points

        // Save the modified document
        document.Save(outputPath);

        Console.WriteLine($"Page 7 resized and saved to '{outputPath}'.");
    }
}
