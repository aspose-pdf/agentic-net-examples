using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "PageSize.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            // GetPageRect now requires a bool indicating whether to consider page rotation
            Aspose.Pdf.Rectangle pageRect = doc.Pages[1].GetPageRect(considerRotation: true);

            // Prepare a readable string with width and height (points)
            string sizeInfo = $"Page 1 dimensions:{Environment.NewLine}" +
                              $"Width : {pageRect.Width}{Environment.NewLine}" +
                              $"Height: {pageRect.Height}{Environment.NewLine}" +
                              "Units: points (1 point = 1/72 inch)";

            // Write the dimensions to a text file
            File.WriteAllText(outputPath, sizeInfo);
        }

        Console.WriteLine($"Page size written to '{outputPath}'.");
    }
}
