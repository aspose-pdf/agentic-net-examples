// Extract Hyperlink Text from Page 2 and Save to CSV
//
// Loads a PDF, extracts the visible text of each link annotation on the second page, retrieves its
// target URI, and writes the link text and URL pairs to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "hyperlinks_page2.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least two pages (1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Get page 2 (Aspose.Pdf uses 1‑based page indexes)
            Page pageTwo = doc.Pages[2];

            // Prepare a list to hold CSV rows (first row is the header)
            List<string> csvLines = new List<string>
            {
                "LinkText,URI"
            };

            // Helper for CSV escaping
            string Escape(string field)
            {
                if (field.Contains('"'))
                    field = field.Replace("\"", "\"\"");
                if (field.Contains(',') || field.Contains('"'))
                    field = $"\"{field}\"";
                return field;
            }

            // Iterate over all annotations on page 2
            foreach (Annotation annotation in pageTwo.Annotations)
            {
                // Process only LinkAnnotation instances
                if (annotation is LinkAnnotation linkAnno)
                {
                    // 1️⃣ Extract the visible hyperlink text that lies inside the annotation rectangle.
                    //    Use TextFragmentAbsorber limited to the annotation's rectangle.
                    string linkText = string.Empty;
                    var textAbsorber = new TextFragmentAbsorber();
                    // Restrict the search area to the annotation rectangle
                    textAbsorber.TextSearchOptions.Rectangle = linkAnno.Rect;
                    pageTwo.Accept(textAbsorber);
                    foreach (TextFragment fragment in textAbsorber.TextFragments)
                    {
                        linkText += fragment.Text;
                    }
                    // Fallback to the annotation's Contents (tooltip) if no text was found.
                    if (string.IsNullOrWhiteSpace(linkText))
                        linkText = linkAnno.Contents ?? string.Empty;

                    // 2️⃣ Retrieve the target URI if the action is a GoToURIAction
                    string uri = string.Empty;
                    if (linkAnno.Action is GoToURIAction uriAction)
                    {
                        uri = uriAction.URI ?? string.Empty;
                    }

                    csvLines.Add($"{Escape(linkText)},{Escape(uri)}");
                }
            }

            // Write all lines to the CSV file
            File.WriteAllLines(outputCsvPath, csvLines);
            Console.WriteLine($"Extracted hyperlinks saved to '{outputCsvPath}'.");
        }
    }
}
