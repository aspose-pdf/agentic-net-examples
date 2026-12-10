// Extract Link Annotation Action Types from PDF
//
// Loads a PDF, iterates through its pages, selects LinkAnnotation objects, records each link's
// concrete action type, and writes the list to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "actions.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document inside a using block for proper disposal
        using (Document doc = new Document(inputPdf))
        {
            List<string> actionTypes = new List<string>();

            // Iterate through all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Directly iterate over the page annotations and pick LinkAnnotation objects
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is LinkAnnotation link && link.Action != null)
                    {
                        // Record the concrete action type name (e.g., "GoToAction", "UriAction")
                        actionTypes.Add(link.Action.GetType().Name);
                    }
                }
            }

            // Write the collected action type names to a text file
            File.WriteAllLines(outputTxt, actionTypes);
        }

        Console.WriteLine($"Action types extracted to '{outputTxt}'.");
    }
}
