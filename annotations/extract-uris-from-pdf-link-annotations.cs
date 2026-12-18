// Extract URIs from Link Annotations in a PDF
//
// Loads a PDF, iterates through all pages to find LinkAnnotation objects, extracts the target URI
// from each GoToURIAction, and writes the collected URIs to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "uris.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Collect all URIs from LinkAnnotations
        List<string> uriList = new List<string>();

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Iterate over all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // We are interested only in LinkAnnotation objects
                    if (annotation is LinkAnnotation linkAnno)
                    {
                        // The correct action type for external URLs is GoToURIAction
                        if (linkAnno.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                        {
                            uriList.Add(uriAction.URI);
                        }
                    }
                }
            }
        }

        // Serialize the list of URIs to JSON with indentation
        string json = JsonSerializer.Serialize(uriList, new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to the output file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Extracted {uriList.Count} URIs to '{outputJsonPath}'.");
    }
}
