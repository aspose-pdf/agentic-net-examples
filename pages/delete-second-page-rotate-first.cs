// Delete Second Page and Rotate First Page in PDF
//
// Shows how to load a PDF with Aspose.Pdf, delete the second page, rotate the first page by 90
// degrees, and save the modified document.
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
        const string outputPath = "DeleteRotateFirst.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete the second page (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 2)
                doc.Pages.Delete(2);

            // Rotate the new first page (original first page) by 90 degrees
            if (doc.Pages.Count >= 1)
                doc.Pages[1].Rotate = Rotation.on90; // use Rotation enum instead of non‑existent RotationAngle

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
