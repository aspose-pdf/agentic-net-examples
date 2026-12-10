// Stamp PDF Page at Center Bottom Using PdfFileStamp
//
// Demonstrates loading a PDF, calculating the midpoint of page 13, and applying a stamp at that
// position using PdfFileStamp. The result is saved as a new PDF file.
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
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF to obtain page dimensions.
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 13 exists.
                if (doc.Pages.Count < 13)
                {
                    Console.Error.WriteLine("The document does not contain page 13.");
                    return;
                }

                // Width of page 13 (used to calculate the stamp origin).
                double pageWidth = doc.Pages[13].PageInfo.Width;
                // SetOrigin expects float, so cast or use float literals.
                float originX = (float)(pageWidth / 2.0);
                float originY = 0f; // bottom edge

                // Build a Facades Stamp that carries the positioning information.
                Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
                stamp.BindPdf(inputPath, 13);               // source PDF + page to use as stamp content
                stamp.SetOrigin(originX, originY);          // position on the target page
                stamp.Pages = new[] { 13 };                 // apply only to page 13 of the target PDF
                stamp.IsBackground = false;                // place stamp in front of existing content

                // Apply the stamp using PdfFileStamp.
                using (PdfFileStamp fileStamp = new PdfFileStamp())
                {
                    fileStamp.BindPdf(inputPath); // target PDF
                    fileStamp.AddStamp(stamp);    // single‑argument AddStamp
                    fileStamp.Save(outputPath);
                }
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
