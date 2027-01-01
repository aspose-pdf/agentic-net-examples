// Add Header Image to PDF Using PdfFileStamp
//
// Demonstrates how to bind a PDF with PdfFileStamp, attach an SVG header image via FileStream,
// position it with a top margin of 25 units, and save the stamped document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string headerSvg = "diagram.svg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(headerSvg))
        {
            Console.Error.WriteLine($"Header image not found: {headerSvg}");
            return;
        }

        // PdfFileStamp works directly on files and implements IDisposable.
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            // Bind the source PDF.
            fileStamp.BindPdf(inputPdf);

            // Create a Stamp object that will hold the header image.
            Aspose.Pdf.Facades.Stamp headerStamp = new Aspose.Pdf.Facades.Stamp();

            // Bind the SVG image using a FileStream.
            using (FileStream imgStream = new FileStream(headerSvg, FileMode.Open, FileAccess.Read))
            {
                headerStamp.BindImage(imgStream);
            }

            // Determine the page height to calculate the Y‑origin (top margin = 25).
            float pageHeight;
            using (Document tempDoc = new Document(inputPdf))
            {
                pageHeight = (float)tempDoc.Pages[1].PageInfo.Height;
            }
            // Set origin: X = 0 (left edge), Y = pageHeight - topMargin.
            headerStamp.SetOrigin(0, pageHeight - 25);

            // Apply the stamp only to the first page.
            headerStamp.Pages = new[] { 1 };
            // Ensure the stamp is placed in front of existing content.
            headerStamp.IsBackground = false;

            // Add the configured stamp to the PdfFileStamp.
            fileStamp.AddStamp(headerStamp);

            // Save the stamped PDF.
            fileStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
