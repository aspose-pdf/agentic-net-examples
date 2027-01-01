// Insert Image into PDF using PdfFileMend
//
// Demonstrates loading a PDF, inserting an image at specific coordinates with PdfFileMend, and
// saving the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string imagePath = "image.jpg";
        const string outputPdf = "output.pdf";

        // Verify that the source PDF and image exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // PdfFileMend may implement IDisposable – we will dispose it manually
        PdfFileMend mend = new PdfFileMend();
        try
        {
            // Load the PDF into the mend object
            mend.BindPdf(inputPdf);

            // Define the page number and coordinates where the image will be placed
            int    pageNumber = 1;   // first page (1‑based indexing)
            float  llx        = 100f; // lower‑left X
            float  lly        = 500f; // lower‑left Y
            float  urx        = 300f; // upper‑right X
            float  ury        = 700f; // upper‑right Y

            // Open the image as a stream – AddImage expects a Stream, not a file path
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                // Insert the image at the specified location
                mend.AddImage(imgStream, pageNumber, llx, lly, urx, ury);
            }

            // Save the modified PDF
            mend.Save(outputPdf);
        }
        finally
        {
            // Dispose if the class implements IDisposable; otherwise this is a harmless cast
            (mend as IDisposable)?.Dispose();
        }

        Console.WriteLine($"Image inserted and PDF saved to '{outputPdf}'.");
    }
}
