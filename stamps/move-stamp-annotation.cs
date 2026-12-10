// Move a Stamp Annotation on Page 5
//
// Demonstrates loading a PDF, locating a stamp annotation on page 5, moving it to new coordinates,
// and saving the updated document.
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

        // Load the PDF using the core Document API (no Facades).
        Document doc = new Document(inputPath);

        // Validate that page 5 exists.
        if (doc.Pages.Count < 5)
        {
            Console.Error.WriteLine("The document does not contain page 5.");
            return;
        }

        // Get page 5 (pages collection is 1‑based).
        Page page = doc.Pages[5];

        // Validate that the requested stamp index exists.
        // In Aspose.Pdf the Annotations collection is also 1‑based.
        if (page.Annotations.Count < 1)
        {
            Console.Error.WriteLine("Page 5 does not contain any annotations.");
            return;
        }

        // Retrieve the stamp annotation at index 1.
        // The task mentions "stamp index 1" – we treat it as the first annotation.
        // If the annotation is not a StampAnnotation we still move it by adjusting its rectangle.
        Annotation stamp = page.Annotations[1];

        // Preserve the original width/height of the stamp.
        double width = stamp.Rect.URX - stamp.Rect.LLX;
        double height = stamp.Rect.URY - stamp.Rect.LLY;

        // New lower‑left corner coordinates (300, 400).
        double newLLX = 300;
        double newLLY = 400;
        double newURX = newLLX + width;
        double newURY = newLLY + height;

        // Apply the new rectangle.
        stamp.Rect = new Rectangle(newLLX, newLLY, newURX, newURY);

        // Save the modified PDF to the desired output location.
        doc.Save(outputPath);

        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
