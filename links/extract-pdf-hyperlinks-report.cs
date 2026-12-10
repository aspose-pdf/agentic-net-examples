// Extract Hyperlinks from PDF and Create Text Report
//
// The example loads a PDF file, scans each page for link annotations, extracts the target URLs, and
// writes them to a plain‑text report.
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
        const string reportPath = "hyperlinks_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        using (StreamWriter writer = new StreamWriter(reportPath, false))
        {
            writer.WriteLine($"Hyperlink report for '{Path.GetFileName(inputPath)}'");
            writer.WriteLine($"Generated on {DateTime.Now}");
            writer.WriteLine();

            bool anyLinks = false;

            // Pages are 1‑based
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                if (page.Annotations == null) continue;

                foreach (Annotation annot in page.Annotations)
                {
                    // Use the correct Aspose.PDF action type for external URLs
                    if (annot is LinkAnnotation link && link.Action is GoToURIAction uriAction)
                    {
                        anyLinks = true;
                        writer.WriteLine($"Page {i}: {uriAction.URI}");
                    }
                }
            }

            if (!anyLinks)
            {
                writer.WriteLine("No hyperlinks found.");
            }
        }

        Console.WriteLine($"Hyperlink report saved to '{reportPath}'.");
    }
}
