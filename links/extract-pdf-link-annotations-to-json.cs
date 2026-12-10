// Extract PDF Link Annotations to JSON
//
// Loads a PDF, iterates through its pages to find LinkAnnotation objects, extracts their rectangle
// coordinates and target URLs, and writes the collected data to a JSON file.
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
    // Simple DTO for JSON output
    public class LinkInfo
    {
        public double X1 { get; set; }   // Lower‑left X
        public double Y1 { get; set; }   // Lower‑left Y
        public double X2 { get; set; }   // Upper‑right X
        public double Y2 { get; set; }   // Upper‑right Y
        public string Url { get; set; } = string.Empty; // Initialized to avoid nullable warning
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "links.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF inside a using block (document‑disposal‑with‑using rule)
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                var links = new List<LinkInfo>();

                // Pages are 1‑based (page-indexing-one-based rule)
                for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
                {
                    Page page = pdfDoc.Pages[pageNum];

                    // Iterate all annotations on the page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // We are interested only in LinkAnnotation objects
                        if (annot is LinkAnnotation linkAnnot)
                        {
                            // Rectangle coordinates
                            Aspose.Pdf.Rectangle rect = linkAnnot.Rect;

                            // Extract URL from GoToURIAction (correct API for current Aspose.Pdf versions)
                            string url = string.Empty;
                            if (linkAnnot.Action is GoToURIAction uriAction && !string.IsNullOrEmpty(uriAction.URI))
                            {
                                url = uriAction.URI;
                            }

                            links.Add(new LinkInfo
                            {
                                X1 = rect.LLX,
                                Y1 = rect.LLY,
                                X2 = rect.URX,
                                Y2 = rect.URY,
                                Url = url
                            });
                        }
                    }
                }

                // Serialize list to JSON (indented for readability)
                JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(links, jsonOptions);

                // Write JSON to file
                File.WriteAllText(outputJsonPath, json);
                Console.WriteLine($"Extracted {links.Count} link(s) to '{outputJsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
