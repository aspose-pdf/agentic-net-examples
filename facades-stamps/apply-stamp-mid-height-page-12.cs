// Apply Stamp at Half Height on a Specific PDF Page
//
// Demonstrates loading a PDF, calculating the page height, setting a stamp origin at (0,
// pageHeight/2) for page 12, and saving the stamped document using Aspose.Pdf.Facades.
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
        const int targetPage = 12;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document to obtain page dimensions
        Document doc = new Document(inputPath);
        if (targetPage < 1 || targetPage > doc.Pages.Count)
        {
            Console.Error.WriteLine($"Page {targetPage} is out of range.");
            return;
        }

        // Compute the Y‑origin (0, pageHeight/2)
        double pageHeight = doc.Pages[targetPage].PageInfo.Height;
        float originX = 0f;
        float originY = (float)(pageHeight / 2.0);

        // Configure the stamp (the stamp itself carries position and target pages)
        Aspose.Pdf.Facades.Stamp stamp = new Aspose.Pdf.Facades.Stamp();
        // Bind a source – here we bind the same page as a placeholder stamp.
        // Replace with your own stamp source if needed.
        stamp.BindPdf(inputPath, targetPage);
        stamp.SetOrigin(originX, originY);
        // Apply only to the desired page
        stamp.Pages = new[] { targetPage };
        // Place the stamp in front of existing content
        stamp.IsBackground = false;

        // Apply the stamp to the document using PdfFileStamp
        using (PdfFileStamp fileStamp = new PdfFileStamp())
        {
            fileStamp.BindPdf(inputPath);
            fileStamp.AddStamp(stamp);
            fileStamp.Save(outputPath);
        }

        Console.WriteLine($"Stamp applied to page {targetPage} at (0, {originY}) and saved as '{outputPath}'.");
    }
}
