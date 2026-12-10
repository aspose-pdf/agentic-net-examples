// Extract Link Annotations and Export to Text Report
//
// Loads a PDF, iterates through its pages to find LinkAnnotation objects, extracts their action
// details, and writes a plain‑text report summarizing each link.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions, GoTo, Uri, Launch, etc. live here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "link_annotations_report.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            StringBuilder reportBuilder = new StringBuilder();

            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];
                if (page.Annotations == null || page.Annotations.Count == 0)
                    continue;

                // Examine each annotation on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only LinkAnnotation objects
                    if (annotation is LinkAnnotation linkAnnotation)
                    {
                        reportBuilder.AppendLine($"Page {pageIndex}: LinkAnnotation");
                        reportBuilder.AppendLine($"  Rect: {linkAnnotation.Rect}");

                        // The Action property can be of various derived types
                        if (linkAnnotation.Action is GoToURIAction uriAction)
                        {
                            reportBuilder.AppendLine("  Action Type: URI");
                            reportBuilder.AppendLine($"  URI: {uriAction.URI}");
                        }
                        else if (linkAnnotation.Action is GoToAction goToAction)
                        {
                            reportBuilder.AppendLine("  Action Type: GoTo");
                            reportBuilder.AppendLine($"  Destination: {goToAction.Destination}");
                        }
                        else if (linkAnnotation.Action is GoToRemoteAction goToRAction)
                        {
                            reportBuilder.AppendLine("  Action Type: GoToR (Remote)");
                            reportBuilder.AppendLine($"  File: {goToRAction.File}");
                            reportBuilder.AppendLine($"  Destination: {goToRAction.Destination}");
                        }
                        else if (linkAnnotation.Action is LaunchAction launchAction)
                        {
                            reportBuilder.AppendLine("  Action Type: Launch");
                            reportBuilder.AppendLine($"  File: {launchAction.File}");
                        }
                        else if (linkAnnotation.Action != null)
                        {
                            // Fallback for any other action types
                            reportBuilder.AppendLine($"  Action Type: {linkAnnotation.Action.GetType().Name}");
                            reportBuilder.AppendLine($"  Action Details: {linkAnnotation.Action}");
                        }
                        else
                        {
                            reportBuilder.AppendLine("  No action associated with this link.");
                        }

                        reportBuilder.AppendLine(); // Blank line for readability
                    }
                }
            }

            // Write the accumulated report to a plain text file
            File.WriteAllText(reportPath, reportBuilder.ToString(), Encoding.UTF8);
            Console.WriteLine($"Link annotation report saved to '{reportPath}'.");
        }
    }
}
