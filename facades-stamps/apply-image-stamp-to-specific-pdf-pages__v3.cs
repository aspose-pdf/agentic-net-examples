using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPdfPath = "stamped_output.pdf";

        if (!System.IO.File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdfPath}");
            return;
        }
        if (!System.IO.File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the PDF document using the core API
        Document pdf = new Document(inputPdfPath);

        // Create an image stamp (core API – Aspose.Pdf.Drawing.ImageStamp)
        ImageStamp imgStamp = new ImageStamp(stampImagePath)
        {
            Background = false,                     // place on top of page content
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Opacity = 0.8f                          // optional transparency
        };

        // Pages to which the stamp will be applied (1‑based indexing)
        int[] pagesToStamp = { 1, 3, 5, 7, 9 };

        foreach (int pageNumber in pagesToStamp)
        {
            // Ensure the page exists in the document
            if (pageNumber <= pdf.Pages.Count)
            {
                pdf.Pages[pageNumber].AddStamp(imgStamp);
            }
        }

        // Save the modified PDF
        pdf.Save(outputPdfPath);

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
