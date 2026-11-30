using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated246.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document using the Document class (PdfPageEditor no longer provides rotation APIs).
        Document pdf = new Document(inputPath);

        // Pages to rotate (1‑based indexing).
        int[] pagesToRotate = { 2, 4, 6 };
        foreach (int pageNumber in pagesToRotate)
        {
            // Ensure the page number exists in the document.
            if (pageNumber > 0 && pageNumber <= pdf.Pages.Count)
            {
                // Rotate the page 90 degrees clockwise.
                pdf.Pages[pageNumber].Rotate = Rotation.on90;
            }
        }

        // Save the modified PDF.
        pdf.Save(outputPath);

        Console.WriteLine($"Rotated PDF saved to '{outputPath}'.");
    }
}
