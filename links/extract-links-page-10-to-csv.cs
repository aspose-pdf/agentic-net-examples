// Extract Links from Page 10 of a PDF to CSV
//
// Loads a PDF, accesses page 10, iterates over link annotations to retrieve external URLs and
// internal page destinations, and writes the results to a CSV file with an index and destination
// column.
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
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "links_page10.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 10 pages (1‑based indexing)
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document has fewer than 10 pages.");
                return;
            }

            // Get page 10 (Aspose.Pdf uses 1‑based page indexing)
            Page page = doc.Pages[10];

            // Prepare CSV output
            using (StreamWriter writer = new StreamWriter(outputCsvPath))
            {
                writer.WriteLine("Index,Destination"); // CSV header

                int linkIndex = 1;

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // We're interested only in link annotations
                    if (annotation is LinkAnnotation link)
                    {
                        // External URL link
                        if (link.Action is GoToURIAction uriAction)
                        {
                            string uri = uriAction.URI ?? string.Empty;
                            writer.WriteLine($"{linkIndex},{uri}");
                            linkIndex++;
                        }
                        // Internal link (GoToAction)
                        else if (link.Action is GoToAction goToAction)
                        {
                            int destPage = ExtractDestinationPageNumber(goToAction);
                            writer.WriteLine($"{linkIndex},Page {destPage}");
                            linkIndex++;
                        }
                        // Other action types can be handled here if needed
                    }
                }
            }

            Console.WriteLine($"Link extraction completed. CSV saved to '{outputCsvPath}'.");
        }
    }

    /// <summary>
    /// Extracts the target page number from a GoToAction.
    /// The GoToAction itself does not expose a direct page number property.
    /// Instead, its Destination (IAppointment) holds an explicit destination
    /// object (e.g., XYZExplicitDestination, FitExplicitDestination, etc.)
    /// which provides a PageNumber property. This helper uses reflection to
    /// obtain that value without depending on a specific destination type.
    /// </summary>
    private static int ExtractDestinationPageNumber(GoToAction action)
    {
        if (action?.Destination == null)
            return 0; // unknown / cannot determine

        var destObj = action.Destination;
        var pageNumberProp = destObj.GetType().GetProperty("PageNumber");
        if (pageNumberProp != null && pageNumberProp.PropertyType == typeof(int))
        {
            return (int)pageNumberProp.GetValue(destObj);
        }
        // Fallback: some destination types expose a Page property (Page object)
        var pageProp = destObj.GetType().GetProperty("Page");
        if (pageProp != null && pageProp.PropertyType == typeof(Page))
        {
            var page = (Page)pageProp.GetValue(destObj);
            return page?.Number ?? 0;
        }
        return 0; // default when not identifiable
    }
}
