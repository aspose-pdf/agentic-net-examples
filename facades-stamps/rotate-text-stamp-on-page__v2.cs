// Rotate Text Stamp on Specific PDF Page
//
// Shows how to create a text stamp rotated 120° and apply it to page 23 of an existing PDF using
// PdfFileStamp.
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
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_stamp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Create a TextStamp and rotate it 120 degrees.
        // ------------------------------------------------------------
        TextStamp textStamp = new TextStamp("Rotated Stamp")
        {
            RotateAngle = 120f,                     // correct property for rotation
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Background = false
        };

        // ------------------------------------------------------------
        // 2. Put the TextStamp on a temporary one‑page PDF.
        // ------------------------------------------------------------
        using (MemoryStream tempPdf = new MemoryStream())
        {
            Document tempDoc = new Document();
            tempDoc.Pages.Add();                     // add a blank page
            tempDoc.Pages[1].AddStamp(textStamp);    // stamp the text on that page
            tempDoc.Save(tempPdf);
            tempPdf.Position = 0;                    // rewind for reading

            // --------------------------------------------------------
            // 3. Configure a Facades.Stamp that points to the temp PDF.
            // --------------------------------------------------------
            Aspose.Pdf.Facades.Stamp facadesStamp = new Aspose.Pdf.Facades.Stamp();
            // BindPdf requires the source PDF and the page number of that PDF to use as the stamp.
            facadesStamp.BindPdf(tempPdf, 1);        // source PDF (the one‑page temp PDF) + page index
            facadesStamp.Pages = new[] { 23 };       // target page(s) in the destination PDF
            facadesStamp.IsBackground = false;      // place stamp in front of existing content

            // --------------------------------------------------------
            // 4. Apply the stamp to the original PDF using PdfFileStamp.
            // --------------------------------------------------------
            using (PdfFileStamp pdfStamp = new PdfFileStamp())
            {
                pdfStamp.BindPdf(inputPath);          // load the original PDF
                pdfStamp.AddStamp(facadesStamp);      // single‑argument overload
                pdfStamp.Save(outputPath);            // write the result
            }
        }

        Console.WriteLine($"Stamp applied and saved to '{outputPath}'.");
    }
}
