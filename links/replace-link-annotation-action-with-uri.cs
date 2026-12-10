// Replace LinkAnnotation Action with GoToURIAction
//
// Loads a PDF, finds a LinkAnnotation by its rectangle coordinates, replaces its existing action
// with a GoToURIAction pointing to a URL, and saves the modified document.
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
        const string outputPath = "output.pdf";

        // Rectangle coordinates of the target LinkAnnotation.
        // Replace these example values with the actual rectangle you need to match.
        const double llx = 100.0; // lower‑left X
        const double lly = 200.0; // lower‑left Y
        const double urx = 300.0; // upper‑right X
        const double ury = 250.0; // upper‑right Y

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages
            foreach (Page page in doc.Pages)
            {
                // Annotations collection is 1‑based
                for (int i = 1; i <= page.Annotations.Count; i++)
                {
                    var annotation = page.Annotations[i];

                    // Process only LinkAnnotation objects
                    if (annotation is LinkAnnotation link)
                    {
                        // Compare rectangle coordinates (tolerance to avoid floating‑point issues)
                        Aspose.Pdf.Rectangle rect = link.Rect; // <-- corrected property
                        if (Math.Abs(rect.LLX - llx) < 0.001 &&
                            Math.Abs(rect.LLY - lly) < 0.001 &&
                            Math.Abs(rect.URX - urx) < 0.001 &&
                            Math.Abs(rect.URY - ury) < 0.001)
                        {
                            // Replace the existing action with a GoToURIAction
                            link.Action = new GoToURIAction("https://example.com");
                            // If only one annotation should be changed, you can break here
                        }
                    }
                }
            }

            // Save the modified PDF (PDF format is the default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
