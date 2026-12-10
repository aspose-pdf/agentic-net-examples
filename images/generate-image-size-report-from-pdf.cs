// Generate Image Size Report from PDF
//
// Loads a PDF, iterates through each page and its images, reads the image width and height,
// calculates the pixel count, and writes a JSON report with the details.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class ImageReportItem
{
    public int PageNumber { get; set; }
    public string ImageName { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double PixelCount { get; set; }
}

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "image_report.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        var report = new List<ImageReportItem>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                int imageCounter = 0;

                // Iterate over images; XImageCollection is not a dictionary
                foreach (XImage img in page.Resources.Images)
                {
                    imageCounter++;
                    double width = img.Width;
                    double height = img.Height;
                    double pixelCount = width * height;

                    report.Add(new ImageReportItem
                    {
                        PageNumber = pageNum,
                        ImageName = $"Image_{imageCounter}",
                        Width = width,
                        Height = height,
                        PixelCount = pixelCount
                    });
                }
            }
        }

        // Serialize the report to formatted JSON
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Image report saved to '{jsonPath}'.");
    }
}