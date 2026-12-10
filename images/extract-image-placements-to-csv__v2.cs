using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // ImagePlacementAbsorber and related types

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "image_placements.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Absorb image placement information from all pages
            ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();
            pdfDoc.Pages.Accept(imgAbsorber);

            // Write the collected data to CSV
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // CSV header
                writer.WriteLine("PageNumber,LLX,LLY,URX,URY");

                // Iterate over each image placement info
                foreach (var info in imgAbsorber.ImagePlacements)
                {
                    // The rectangle is an Aspose.Pdf.Rectangle (1‑based coordinates)
                    Aspose.Pdf.Rectangle rect = info.Rectangle;

                    // The page number is obtained from the Page property, not a PageNumber member
                    int pageNumber = info.Page.Number;

                    // Export as comma‑separated values
                    writer.WriteLine($"{pageNumber},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                }
            }

            Console.WriteLine($"Image placement data exported to '{outputCsvPath}'.");
        }
    }
}
