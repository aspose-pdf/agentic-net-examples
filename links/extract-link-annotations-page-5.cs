// Extract Link Annotation Rectangles from Page 5
//
// Loads a PDF, accesses page 5, extracts all link annotations, and writes their rectangle
// coordinates to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "links_page5.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that the document contains at least 5 pages (1‑based indexing)
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The document has fewer than 5 pages.");
                    return;
                }

                // Retrieve page 5 (Aspose.Pdf uses 1‑based page indexing)
                Page page = doc.Pages[5];

                // Open a StreamWriter to record rectangle coordinates
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Iterate over all annotations on the page
                    foreach (Annotation annotation in page.Annotations)
                    {
                        // Process only link annotations
                        if (annotation is LinkAnnotation link)
                        {
                            // Get the rectangle defining the clickable area
                            Aspose.Pdf.Rectangle rect = link.Rect;

                            // Write coordinates as: lower-left X, lower-left Y, upper-right X, upper-right Y
                            writer.WriteLine($"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                        }
                    }
                }

                Console.WriteLine($"Link annotation rectangles saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}