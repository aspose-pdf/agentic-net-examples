// Extract PDF Link Annotations to CSV
//
// Loads a PDF file, iterates through its pages, extracts hyperlink annotations (URI actions), and
// writes the link number, page index, and URI to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "links.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Use a StringBuilder to accumulate CSV lines
        StringBuilder csvBuilder = new StringBuilder();
        // Header row
        csvBuilder.AppendLine("Number,PageIndex,URI");

        int linkCounter = 0;

        // Wrap Document in a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf (see page-indexing-one-based rule)
            for (int pageIdx = 1; pageIdx <= pdfDoc.Pages.Count; pageIdx++)
            {
                Page page = pdfDoc.Pages[pageIdx];

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // We are interested only in link annotations
                    if (annotation is LinkAnnotation linkAnno && linkAnno.Action is GoToURIAction uriAction)
                    {
                        linkCounter++;
                        // Escape double quotes in the URI for CSV compliance
                        string escapedUri = uriAction.URI.Replace("\"", "\"\"");
                        csvBuilder.AppendLine($"{linkCounter},{pageIdx},\"{escapedUri}\"");
                    }
                }
            }
        }

        // Write the CSV content to file
        File.WriteAllText(outputCsvPath, csvBuilder.ToString(), Encoding.UTF8);
        Console.WriteLine($"Extraction complete. {linkCounter} link(s) written to '{outputCsvPath}'.");
    }
}