// Extract Link Action Types from Page 13 of a PDF
//
// Loads a PDF, selects page 13, extracts all link annotations and writes each link's action type to
// a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "links_page13.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Verify the document has at least 13 pages (1‑based indexing)
                if (doc.Pages.Count < 13)
                {
                    Console.Error.WriteLine("Document contains fewer than 13 pages.");
                    return;
                }

                Page page = doc.Pages[13]; // page 13

                List<string> lines = new List<string>();

                // Iterate over annotations and collect link actions
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is LinkAnnotation link)
                    {
                        string actionType = link.Action?.GetType().Name ?? "None";
                        lines.Add(actionType);
                    }
                }

                // Write the list of action types to a text file
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Extracted {lines.Count} link actions to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}