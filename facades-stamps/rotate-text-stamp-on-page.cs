// Rotate Text Stamp on Specific PDF Page
//
// Shows how to create a temporary PDF with a rotated text stamp and apply it to page 21 of another
// PDF using PdfFileStamp.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_rotated_stamp.pdf";
        const string stampText  = "Rotated Stamp";
        const string tempStampPdf = "temp_stamp.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // -------------------------------------------------------------------
        // 1. Create a one‑page PDF that contains the text stamp we want to apply.
        //    The TextStamp uses the RotateAngle property (not Rotation).
        // -------------------------------------------------------------------
        var tempDoc = new Document();
        var tempPage = tempDoc.Pages.Add();
        var textStamp = new TextStamp(stampText)
        {
            RotateAngle = 30f,                     // rotate 30 degrees around the centre
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            Background = false                    // transparent background
        };
        tempPage.AddStamp(textStamp);
        tempDoc.Save(tempStampPdf);

        // -------------------------------------------------------------------
        // 2. Load the target PDF with PdfFileStamp and configure a Facades.Stamp.
        //    PdfFileStamp.AddStamp accepts a single Aspose.Pdf.Facades.Stamp object.
        // -------------------------------------------------------------------
        using (var pdfStamp = new PdfFileStamp())
        {
            // Bind the target PDF (the document we want to modify)
            pdfStamp.BindPdf(inputPath);

            // Create a Stamp that uses the temporary PDF page as its source.
            var stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(tempStampPdf, 1);          // source PDF page containing the text
            stamp.Pages = new[] { 21 };              // apply to page 21 of the target PDF
            stamp.IsBackground = false;              // place stamp in front of existing content
            stamp.Rotation = 30f;                    // additional rotation if needed (degrees)
            // Optional: set origin if you want a specific position
            // stamp.SetOrigin(100f, 200f);

            // Apply the stamp
            pdfStamp.AddStamp(stamp);

            // Save the modified PDF
            pdfStamp.Save(outputPath);
        }

        // Clean up the temporary stamp PDF
        if (File.Exists(tempStampPdf))
        {
            File.Delete(tempStampPdf);
        }

        Console.WriteLine($"Rotated stamp applied and saved to '{outputPath}'.");
    }
}
