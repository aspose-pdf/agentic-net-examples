// Move a Stamp Annotation on a PDF Page
//
// Shows how to load a PDF, locate a stamp annotation by its Name on page 9, reposition it to new
// coordinates, and save the updated document.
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

        // Load the PDF with the core Document API.
        Document pdfDoc = new Document(inputPath);

        // Ensure the requested page exists (pages are 1‑based).
        if (pdfDoc.Pages.Count < 9)
        {
            Console.Error.WriteLine("The document does not contain page 9.");
            return;
        }

        Page page = pdfDoc.Pages[9];
        bool stampMoved = false;

        // Find the stamp annotation with Name "stampI" and reposition it.
        foreach (Annotation annot in page.Annotations)
        {
            if (annot is StampAnnotation stamp && stamp.Name == "stampI")
            {
                // Preserve the original stamp size.
                double width = stamp.Rect.URX - stamp.Rect.LLX;
                double height = stamp.Rect.URY - stamp.Rect.LLY;

                // Set the new lower‑left corner to (900, 900).
                stamp.Rect = new Rectangle(900, 900, 900 + width, 900 + height);
                stampMoved = true;
                break;
            }
        }

        if (!stampMoved)
        {
            Console.Error.WriteLine("Stamp with Name 'stampI' not found on page 9.");
            return;
        }

        // Save the modified PDF.
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
