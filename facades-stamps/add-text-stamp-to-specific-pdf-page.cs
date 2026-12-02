using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "report.pdf";
        const string outputPath = "report_custom.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPath))
        {
            // Verify that page 2 exists
            if (pdfDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Create a text stamp with the required properties
            TextStamp textStamp = new TextStamp("Sample Text")
            {
                XIndent = 200,          // origin X
                YIndent = 100,          // origin Y
                Background = false      // place in foreground
            };

            // Add the stamp to page 2 (pages are 1‑based)
            pdfDoc.Pages[2].AddStamp(textStamp);

            // Save the modified PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
