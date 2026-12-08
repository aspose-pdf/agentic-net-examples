using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPdfPath = "target.pdf";
        const string stampPdfPath  = "stamp.pdf";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(targetPdfPath))
        {
            Console.Error.WriteLine($"Target PDF not found: {targetPdfPath}");
            return;
        }
        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdfPath}");
            return;
        }

        // Load the PDF that will receive the stamp.
        using (Document targetDoc = new Document(targetPdfPath))
        {
            // Load the PDF that provides the stamp content.
            using (Document stampDoc = new Document(stampPdfPath))
            {
                // Verify that page 15 exists in the target document.
                if (targetDoc.Pages.Count < 15)
                {
                    Console.Error.WriteLine("Target PDF has fewer than 15 pages.");
                    return;
                }

                // Get the target page (pages are 1‑based).
                Page page15 = targetDoc.Pages[15];

                // Create a PDF page stamp from the first page of the stamp PDF.
                PdfPageStamp pdfStamp = new PdfPageStamp(stampDoc.Pages[1])
                {
                    // Set the desired height (in points). Width will be scaled proportionally.
                    Height = 100
                };

                // Add the stamp to the target page.
                page15.AddStamp(pdfStamp);
            }

            // Save the modified PDF.
            targetDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
