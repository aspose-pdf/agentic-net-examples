// Add Header Image to PDF Using PdfFileStamp
//
// Shows how to bind an existing PDF, insert a header image from a file stream with a top margin,
// and save the stamped document using Aspose.Pdf.Facades.PdfFileStamp.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath = "photo.jpg";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Header image not found: {imagePath}");
            return;
        }

        // Create the PdfFileStamp facade (does NOT implement IDisposable)
        PdfFileStamp pdfStamp = new PdfFileStamp();

        // Bind the source PDF document
        pdfStamp.BindPdf(inputPdfPath);

        // Add the header image using a FileStream with a top margin of 3 points
        using (FileStream imgStream = File.OpenRead(imagePath))
        {
            // PdfFileStamp provides AddHeader overloads that accept a Stream and a margin.
            pdfStamp.AddHeader(imgStream, 3f);
        }

        // Save the stamped PDF to the output file
        pdfStamp.Save(outputPdfPath);
        pdfStamp.Close();

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
