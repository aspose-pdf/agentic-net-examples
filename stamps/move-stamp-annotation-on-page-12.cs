// Move Stamp Annotation on Page 12
//
// Demonstrates loading a PDF, locating a stamp annotation by its Name on a specific page, moving it
// to new coordinates, and saving the updated document.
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

        // Load the PDF with the core Document API (no Facades).
        Document pdfDoc = new Document(inputPath);

        // Ensure the requested page exists (pages are 1‑based).
        if (pdfDoc.Pages.Count < 12)
        {
            Console.Error.WriteLine("The document does not contain page 12.");
            return;
        }

        Page page = pdfDoc.Pages[12];
        bool stampMoved = false;

        // Find the stamp annotation with the specified Name (Id is not a property of StampAnnotation) and reposition it.
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp && stamp.Name == "stampL")
            {
                // Preserve the original stamp size.
                double width = stamp.Rect.URX - stamp.Rect.LLX;
                double height = stamp.Rect.URY - stamp.Rect.LLY;

                // Move the stamp so its lower‑left corner is at (1200,1200).
                stamp.Rect = new Rectangle(1200, 1200, 1200 + width, 1200 + height);
                stampMoved = true;
                break;
            }
        }

        if (!stampMoved)
        {
            Console.Error.WriteLine("Stamp with Name 'stampL' not found on page 12.");
        }
        else
        {
            pdfDoc.Save(outputPath);
            Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
        }
    }
}
