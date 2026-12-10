// Extract Watermark Coordinates from PDF to CSV
//
// Loads a PDF, iterates through each page's annotations, extracts the bounding rectangle of any
// WatermarkAnnotation, and writes the coordinates to a CSV report.
//
// Aspose.PDF for .NET 26.11.0 example (Watermarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "watermarks_report.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Document and StreamWriter are wrapped in using blocks for deterministic disposal
            using (Document doc = new Document(inputPath))
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                // CSV header
                writer.WriteLine("PageNumber,LLX,LLY,URX,URY");

                // Pages are 1‑based (Aspose.Pdf uses 1‑based indexing)
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Iterate over all annotations on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Watermarks are represented by WatermarkAnnotation
                        if (annot is WatermarkAnnotation watermark)
                        {
                            // Use the correct property to obtain the bounding rectangle.
                            // In Aspose.Pdf the WatermarkAnnotation exposes its bounds via the 'Rect' property.
                            Aspose.Pdf.Rectangle rect = watermark.Rect;
                            writer.WriteLine($"{i},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                        }
                    }
                }
            }

            Console.WriteLine($"Watermark report saved to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
