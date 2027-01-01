// Insert Image into PDF using PdfFileMend
//
// Shows how to bind an existing PDF, add an image to a specific page, and save the modified
// document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string imagePath = "image.jpg";
        const string outputPath = "output.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePath}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a PdfFileMend instance (facade for PDF modifications)
        var mend = new PdfFileMend();

        // Bind the source PDF to the mend object
        mend.BindPdf(sourcePath);

        // Insert the image on page 1 using the correct AddImage method.
        // Coordinates are in points (1 point = 1/72 inch). Use float values as required by the API.
        float llx = 100f; // lower‑left X
        float lly = 500f; // lower‑left Y
        float urx = 300f; // upper‑right X
        float ury = 700f; // upper‑right Y
        mend.AddImage(imagePath, 1, llx, lly, urx, ury);

        // Save the modified PDF to the output file
        mend.Save(outputPath);
        mend.Close();

        Console.WriteLine($"Image inserted and saved to '{outputPath}'.");
    }
}
