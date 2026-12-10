// Extract Link Annotations and Summarize per PDF Page
//
// Loads a PDF, counts the LinkAnnotation objects on each page, and writes a text file summarizing
// the number of links per page.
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
        const string inputPdf = "input.pdf";
        const string summaryPath = "link_summary.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Array to store the count of link annotations per page
            int[] linksPerPage = new int[doc.Pages.Count];

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                int linkCount = 0;

                // Iterate over all annotations on the current page
                foreach (Annotation annot in page.Annotations)
                {
                    // LinkAnnotation represents a hyperlink annotation
                    if (annot is LinkAnnotation)
                    {
                        linkCount++;
                    }
                }

                linksPerPage[i - 1] = linkCount;
            }

            // Prepare summary lines
            string[] lines = new string[doc.Pages.Count + 1];
            lines[0] = $"Total pages: {doc.Pages.Count}";
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                lines[i] = $"Page {i}: {linksPerPage[i - 1]} link annotation(s)";
            }

            // Write the summary to a text file
            File.WriteAllLines(summaryPath, lines);
        }

        Console.WriteLine($"Link summary written to '{summaryPath}'.");
    }
}