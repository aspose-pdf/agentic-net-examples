// Extract Images from PDF and Generate Page Mapping Report
//
// Loads a PDF, extracts each image on every page as a JPEG file, and creates a text report that
// maps each saved image filename to its source page number.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf   = "input.pdf";          // source PDF
        const string imagesDir  = "ExtractedImages";    // folder for JPEG files
        const string reportPath = "image_report.txt";   // mapping report

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(imagesDir);

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Open report file for writing
                using (StreamWriter report = new StreamWriter(reportPath, false))
                {
                    // Pages are 1‑based in Aspose.Pdf
                    for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                    {
                        Page page = doc.Pages[pageNum];
                        int imgIndex = 1;

                        // Iterate over all images on the page
                        foreach (XImage img in page.Resources.Images)
                        {
                            // Build a unique JPEG filename per page and image index
                            string fileName = $"image_page{pageNum}_{imgIndex}.jpg";
                            string filePath = Path.Combine(imagesDir, fileName);

                            // Save the image as JPEG – XImage.Save expects a Stream
                            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                            {
                                img.Save(fs);
                            }

                            // Write mapping entry to the report
                            report.WriteLine($"{fileName} -> Page {pageNum}");

                            imgIndex++;
                        }
                    }
                }
            }

            Console.WriteLine($"Images extracted to '{imagesDir}'. Report written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
