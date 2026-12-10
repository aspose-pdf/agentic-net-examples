// Extract PDF Link Annotations to CSV
//
// Loads a PDF, scans pages 20‑22 for link annotations with URI actions, and writes each link's
// index and URL to a CSV file.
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
        const string csvPath   = "links.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                int startPage = 20;
                int endPage   = 22;

                // Verify the document has enough pages
                if (doc.Pages.Count < startPage)
                {
                    Console.WriteLine("Document has fewer than 20 pages. No links extracted.");
                    return;
                }

                // Adjust endPage if the document is shorter than 22 pages
                if (doc.Pages.Count < endPage)
                    endPage = doc.Pages.Count;

                // Create the CSV file
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    // CSV header
                    writer.WriteLine("Index,URI");

                    int linkIndex = 1;

                    // Pages are 1‑based in Aspose.Pdf
                    for (int i = startPage; i <= endPage; i++)
                    {
                        Page page = doc.Pages[i];

                        // Iterate over all annotations on the page
                        foreach (Annotation annotation in page.Annotations)
                        {
                            // Process only link annotations with a URI action
                            if (annotation is LinkAnnotation linkAnno && linkAnno.Action is GoToURIAction uriAction)
                            {
                                string uri = uriAction.URI ?? string.Empty;
                                // Escape double quotes for CSV compliance
                                string escapedUri = uri.Replace("\"", "\"\"");
                                writer.WriteLine($"{linkIndex},\"{escapedUri}\"");
                                linkIndex++;
                            }
                        }
                    }
                }

                Console.WriteLine($"Links extracted to '{csvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
