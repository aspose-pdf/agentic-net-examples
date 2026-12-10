// Resize PDF Pages Using Scaling Factors
//
// Demonstrates how to enlarge all pages of a PDF by 110% width and 120% height using
// PdfFileEditor.ResizeContents with margin‑based resize parameters.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output6.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Prepare an array with all page numbers.
        int[] pages = Enumerable.Range(1, doc.Pages.Count).ToArray();

        // Desired scaling factors.
        const double scaleX = 1.10; // 110% width
        const double scaleY = 1.20; // 120% height

        // Calculate negative margins that achieve the required scaling.
        // When margins are negative, the content area becomes larger than the page size,
        // effectively scaling the page contents.
        double pageWidth = doc.Pages[1].PageInfo.Width;
        double pageHeight = doc.Pages[1].PageInfo.Height;
        double marginLeftRight = -pageWidth * (scaleX - 1) / 2.0; // same for left and right
        double marginTopBottom = -pageHeight * (scaleY - 1) / 2.0; // same for top and bottom

        // Create resize parameters using the Margins factory method.
        var resizeParams = PdfFileEditor.ContentsResizeParameters.Margins(
            marginLeftRight, // left
            marginLeftRight, // right
            marginTopBottom, // top
            marginTopBottom  // bottom
        );

        // Apply the resize operation.
        new PdfFileEditor().ResizeContents(doc, pages, resizeParams);

        // Save the modified document.
        doc.Save(outputPath);

        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
