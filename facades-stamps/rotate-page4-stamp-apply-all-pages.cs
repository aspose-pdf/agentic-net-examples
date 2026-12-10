// Rotate PDF Page 4 as Stamp and Apply to All Pages
//
// Demonstrates how to bind a specific page of a PDF as a stamp, rotate it 45°, and apply it to
// every page of the document using PdfFileStamp.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";
        const string outputPdf = "rotatedPage4.pdf";

        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdf}");
            return;
        }

        try
        {
            // Bind the target PDF (the document that will receive the stamp)
            using (PdfFileStamp fileStamp = new PdfFileStamp())
            {
                fileStamp.BindPdf(sourcePdf);

                // Create a Stamp object that uses page 4 of the same PDF as its content
                var stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindPdf(sourcePdf, 4); // source PDF + page number to use as stamp

                // Rotate the stamp 45 degrees
                stamp.Rotation = 45; // degrees

                // By default the stamp is applied to all pages, so no extra page range handling is needed
                fileStamp.AddStamp(stamp);

                // Save the result
                fileStamp.Save(outputPdf);
            }

            Console.WriteLine($"Stamp applied and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
