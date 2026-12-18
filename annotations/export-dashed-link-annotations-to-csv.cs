// Export Dashed Link Annotations to CSV
//
// Loads a PDF, finds LinkAnnotations whose border style is dashed, and writes their rectangle
// coordinates to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "link_annotations.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                // CSV header
                writer.WriteLine("Page,LLX,LLY,URX,URY");

                // Pages are 1‑based
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    foreach (Annotation annot in page.Annotations)
                    {
                        // Only LinkAnnotations
                        if (annot is LinkAnnotation link)
                        {
                            // Border must exist and be dashed
                            if (link.Border != null && link.Border.Style == BorderStyle.Dashed)
                            {
                                Aspose.Pdf.Rectangle rect = link.Rect;
                                writer.WriteLine($"{i},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"Exported dashed link annotations to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}