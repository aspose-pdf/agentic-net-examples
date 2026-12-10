// Extract Link Annotation URLs from PDF
//
// Loads a PDF file, iterates through each page, finds LinkAnnotation objects with a GoToURIAction,
// and outputs the collected URIs as a JSON array.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        var linkUris = new List<string>();

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only LinkAnnotation objects with a GoToURIAction
                    if (annot is LinkAnnotation link && link.Action is GoToURIAction uriAction)
                    {
                        if (!string.IsNullOrEmpty(uriAction.URI))
                        {
                            linkUris.Add(uriAction.URI);
                        }
                    }
                }
            }
        }

        // Serialize the collected URIs to a JSON array
        string json = JsonSerializer.Serialize(linkUris, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);
    }
}
