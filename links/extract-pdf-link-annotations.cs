// Extract PDF Link Annotations to a Text File
//
// Loads a PDF, iterates through all pages to find link annotations, resolves each link's
// destination (URL, internal page, remote file, etc.) and writes the page number and destination to
// a plain‑text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "links.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        var lines = new List<string>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is LinkAnnotation link)
                    {
                        string destination = GetLinkDestination(link);
                        lines.Add($"Page {i}: {destination}");
                    }
                }
            }
        }

        // Write the collected link information to a plain‑text file
        File.WriteAllLines(outputPath, lines);
        Console.WriteLine($"Link list saved to '{outputPath}'.");
    }

    // Resolve a LinkAnnotation's destination to a readable string using reflection
    // This avoids compile‑time dependencies on specific Aspose.Pdf versions.
    static string GetLinkDestination(LinkAnnotation link)
    {
        if (link.Action == null)
            return "No action";

        var action = link.Action;
        var typeName = action.GetType().Name;

        // ----- External URL (UriAction) -----
        if (typeName.Equals("UriAction", StringComparison.OrdinalIgnoreCase))
        {
            // UriAction typically exposes a property named "URI" (string)
            var uriProp = action.GetType().GetProperty("URI", BindingFlags.Public | BindingFlags.Instance);
            var uriValue = uriProp?.GetValue(action) as string;
            return $"URL = {uriValue}";
        }

        // ----- Internal page / named destination (GoToAction) -----
        if (typeName.Equals("GoToAction", StringComparison.OrdinalIgnoreCase))
        {
            // Try to obtain a page number via DestinationPage or DestinationPageNumber
            int? pageNumber = null;

            // DestinationPage (type Page)
            var destPageProp = action.GetType().GetProperty("DestinationPage", BindingFlags.Public | BindingFlags.Instance);
            if (destPageProp != null)
            {
                var pageObj = destPageProp.GetValue(action) as Page;
                if (pageObj != null)
                    pageNumber = pageObj.Number;
            }

            // DestinationPageNumber (type int)
            if (!pageNumber.HasValue)
            {
                var destPageNumProp = action.GetType().GetProperty("DestinationPageNumber", BindingFlags.Public | BindingFlags.Instance);
                if (destPageNumProp != null)
                {
                    var val = destPageNumProp.GetValue(action);
                    if (val is int n)
                        pageNumber = n;
                }
            }

            if (pageNumber.HasValue)
                return $"GoTo page {pageNumber.Value}";

            // Named destination – property may be called "Destination" (string) or "NamedDestination"
            var destProp = action.GetType().GetProperty("Destination", BindingFlags.Public | BindingFlags.Instance);
            if (destProp != null)
            {
                var destVal = destProp.GetValue(action);
                if (destVal != null)
                    return $"GoTo named destination '{destVal}'";
            }

            var namedDestProp = action.GetType().GetProperty("NamedDestination", BindingFlags.Public | BindingFlags.Instance);
            if (namedDestProp != null)
            {
                var nd = namedDestProp.GetValue(action) as string;
                if (!string.IsNullOrEmpty(nd))
                    return $"GoTo named destination '{nd}'";
            }

            return "GoTo (unknown)";
        }

        // ----- Remote URL (GoToRemoteAction) -----
        if (typeName.Equals("GoToRemoteAction", StringComparison.OrdinalIgnoreCase))
        {
            var fileProp = action.GetType().GetProperty("File", BindingFlags.Public | BindingFlags.Instance);
            var destProp = action.GetType().GetProperty("Destination", BindingFlags.Public | BindingFlags.Instance);
            var file = fileProp?.GetValue(action) as string;
            var dest = destProp?.GetValue(action) as string;
            return $"Remote link to file '{file}', destination '{dest}'";
        }

        // ----- Launch (file open) -----
        if (typeName.Equals("LaunchAction", StringComparison.OrdinalIgnoreCase))
        {
            var fileProp = action.GetType().GetProperty("File", BindingFlags.Public | BindingFlags.Instance);
            var file = fileProp?.GetValue(action) as string;
            return $"Launch file '{file}'";
        }

        // Fallback for any other action types
        return $"Action type {typeName}";
    }
}
