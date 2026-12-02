using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf   = "guide.pdf";
        const string stampImage = "stamp.png";
        const string outputPdf  = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Create a Facades stamp bound to the image
        var imageStamp = new Aspose.Pdf.Facades.Stamp();
        imageStamp.BindImage(stampImage);
        imageStamp.Rotation = 45;               // rotate 45 degrees
        imageStamp.IsBackground = false;        // place above page content
        // Optional positioning – if you need explicit placement you can set XIndent/YIndent
        // imageStamp.XIndent = 100; // example X offset
        // imageStamp.YIndent = 100; // example Y offset

        // Apply the stamp to all pages using PdfFileStamp
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(imageStamp); // PageNumber = 0 (default) → all pages
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
