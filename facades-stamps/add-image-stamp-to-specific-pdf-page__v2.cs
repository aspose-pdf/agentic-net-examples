using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "stamped_output.pdf";
        const string stampImage = "stamp.png"; // image to use as stamp

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Bind the PDF to the PdfFileStamp facade
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);

            // Create a Facade Stamp, bind the image and set its size
            Stamp stamp = new Stamp();
            stamp.BindImage(stampImage);
            stamp.SetImageSize(400, 400); // width, height in points
            // Optional: set origin (lower‑left corner) – default is (0,0)
            // stamp.SetOrigin(0, 0);
            stamp.IsBackground = false; // place in front of existing content
            stamp.Pages = new[] { 37 };   // apply only to page 37

            // Add the configured stamp to the PDF
            pdfStamp.AddStamp(stamp);

            // Save the modified PDF
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
