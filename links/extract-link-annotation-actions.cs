// Extract Link Annotation Actions to CSV
//
// The example opens a PDF, iterates through each page's link annotations, retrieves the concrete
// Action type for each link, and writes a CSV file mapping page numbers and annotation indexes to
// those actions.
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
        const string csvPath   = "link_actions.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document and StreamWriter in using blocks for deterministic disposal
        using (Document doc = new Document(inputPath))
        using (StreamWriter writer = new StreamWriter(csvPath))
        {
            // CSV header
            writer.WriteLine("PageNumber,AnnotationIndex,ActionType");

            // Pages are 1‑based in Aspose.Pdf (see page-indexing-one-based rule)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                int linkIndex = 0;

                // Iterate all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only LinkAnnotation objects
                    if (annot is LinkAnnotation link)
                    {
                        // Get the concrete Action type name; fallback to "None"
                        string actionType = link.Action?.GetType().Name ?? "None";

                        // Write mapping: page number, link index on that page, action type
                        writer.WriteLine($"{pageNum},{linkIndex},{actionType}");
                        linkIndex++;
                    }
                }
            }
        }

        Console.WriteLine($"CSV mapping saved to '{csvPath}'.");
    }
}