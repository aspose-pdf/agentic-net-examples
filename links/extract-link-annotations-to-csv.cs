// Extract Link Annotations and Their Action Types to CSV
//
// Loads a PDF, iterates through its pages to find LinkAnnotation objects, retrieves the type of
// each annotation's Action, and writes the results to a CSV file.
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
        const string inputPdf  = "input.pdf";
        const string outputCsv = "link_annotations.csv";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // Prepare CSV writer
                using (StreamWriter writer = new StreamWriter(outputCsv, false))
                {
                    // Write CSV header
                    writer.WriteLine("PageNumber,AnnotationIndex,ActionType");

                    // Pages are 1‑based in Aspose.Pdf
                    for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                    {
                        Page page = doc.Pages[pageNum];
                        if (page.Annotations == null) continue;

                        int annotationIdx = 0;
                        foreach (Annotation annot in page.Annotations)
                        {
                            // Filter only LinkAnnotation objects
                            if (annot is LinkAnnotation linkAnnot)
                            {
                                annotationIdx++;

                                // Determine the concrete Action type (may be null)
                                string actionType = linkAnnot.Action?.GetType().Name ?? "None";

                                // Write a CSV line
                                writer.WriteLine($"{pageNum},{annotationIdx},{actionType}");
                            }
                        }
                    }
                }

                Console.WriteLine($"Link annotation report written to '{outputCsv}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}