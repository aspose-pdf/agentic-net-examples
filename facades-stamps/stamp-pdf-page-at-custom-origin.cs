// Stamp PDF Page at Custom Origin Using PdfFileStamp
//
// Loads a PDF, retrieves the height of page 29, sets a stamp origin 50 units from the left and 50
// units from the top edge, applies the stamp to page 29, and saves the stamped document using the
// PdfFileStamp facade.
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

        // Load the target PDF with PdfFileStamp (facade for stamping)
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);

            // Get the height of page 29 using the core Document API
            Document doc = new Document(inputPath);
            double pageHeight = doc.Pages[29].PageInfo.Height;

            // Set origin using float values – SetOrigin expects float parameters
            float originX = 50f;
            float originY = (float)(pageHeight - 50); // 50 units from the top edge

            // Build a Stamp object – this carries all positioning information.
            // Fully qualify the Stamp type to avoid ambiguity between Aspose.Pdf.Stamp
            // and Aspose.Pdf.Facades.Stamp.
            Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
            stamp.BindPdf(inputPath, 29);          // source of the stamp content (page 29 of the source PDF)
            stamp.SetOrigin(originX, originY);     // position on the target page
            stamp.Pages = new[] { 29 };            // apply only to page 29 of the target PDF
            stamp.IsBackground = false;           // place stamp in front of existing content

            // Apply the stamp to the document
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
