// Move Stamp Annotation by ID on PDF Page
//
// Shows how to load a PDF, locate a stamp annotation with a specific name on page 2, move it to new
// coordinates while keeping its original size, and save the updated document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the core Document class
        Document pdfDoc = new Document(inputPath);

        // Page numbers are 1‑based; get page 2
        Page page = pdfDoc.Pages[2];

        // Find the stamp annotation with Name "stampB"
        StampAnnotation stamp = null;
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation s && s.Name == "stampB")
            {
                stamp = s;
                break;
            }
        }

        if (stamp == null)
        {
            Console.Error.WriteLine("Stamp with Name 'stampB' not found on page 2.");
            return;
        }

        // Move the stamp to (200,200) while preserving its original size
        double width = stamp.Rect.URX - stamp.Rect.LLX;
        double height = stamp.Rect.URY - stamp.Rect.LLY;
        stamp.Rect = new Aspose.Pdf.Rectangle(200, 200, 200 + width, 200 + height);

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
