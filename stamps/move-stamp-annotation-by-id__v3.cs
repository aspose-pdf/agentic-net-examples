// Move Stamp Annotation by Id on a Specific Page
//
// Demonstrates loading a PDF, locating a stamp annotation by its Id on a given page, moving it to
// new coordinates while preserving its size, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampId    = "stampM";
        const int    pageNumber = 13;
        const double newX       = 1300;
        const double newY       = 1300;

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document API
        Document pdfDoc = new Document(inputPath);

        // Ensure the requested page exists
        if (pageNumber < 1 || pageNumber > pdfDoc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist. Document has {pdfDoc.Pages.Count} pages.");
            return;
        }

        Page page = pdfDoc.Pages[pageNumber];
        StampAnnotation targetStamp = null;

        // Find the stamp annotation with the specified Name (Id) on the page
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp && stamp.Name == stampId)
            {
                targetStamp = stamp;
                break;
            }
        }

        if (targetStamp == null)
        {
            Console.Error.WriteLine($"Stamp with Id '{stampId}' not found on page {pageNumber}.");
            return;
        }

        // Preserve the original width/height and move to the new coordinates
        double width  = targetStamp.Rect.Width;
        double height = targetStamp.Rect.Height;
        targetStamp.Rect = new Rectangle(newX, newY, newX + width, newY + height);

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Stamp '{stampId}' on page {pageNumber} moved to ({newX},{newY}) and saved to '{outputPath}'.");
    }
}
