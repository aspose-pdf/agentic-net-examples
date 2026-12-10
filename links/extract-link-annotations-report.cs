// Extract Link Annotations and Generate PDF Report
//
// The example loads a PDF, iterates through its pages, extracts all LinkAnnotation objects and
// their associated actions (GoTo, GoToRemote, URI), and writes a plain‑text summary report.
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
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "LinkAnnotationsReport.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        var reportLines = new List<string>();
        reportLines.Add($"Link Annotation Report for \"{Path.GetFileName(inputPdfPath)}\"");
        reportLines.Add($"Generated on {DateTime.Now}");
        reportLines.Add(string.Empty);

        // Load the PDF document inside a using block (lifecycle rule)
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based (global rule)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];
                if (page.Annotations == null || page.Annotations.Count == 0)
                    continue;

                foreach (Annotation annotation in page.Annotations)
                {
                    // Process only LinkAnnotation instances
                    if (annotation is LinkAnnotation linkAnno)
                    {
                        string line = $"Page {pageIndex}: ";

                        // Determine the type of action associated with the link
                        if (linkAnno.Action is GoToAction goTo)
                        {
                            // Destination can be a page number or a named destination
                            string destInfo = "GoTo - ";
                            if (goTo.Destination is XYZExplicitDestination xyz)
                            {
                                destInfo += $"Page {xyz.PageNumber}, X={xyz.Left}, Y={xyz.Top}, Zoom={xyz.Zoom}";
                            }
                            else if (goTo.Destination != null)
                            {
                                // Fallback: use the destination's string representation
                                destInfo += $"Destination {goTo.Destination}";
                            }
                            else
                            {
                                destInfo += "(no destination)";
                            }
                            line += destInfo;
                        }
                        else if (linkAnno.Action is GoToRemoteAction goToR)
                        {
                            // Remote GoTo (to another PDF)
                            string remoteFile = goToR.File?.Name ?? "<unknown>";
                            string destInfo = $"GoToR - File \"{remoteFile}\"";
                            if (goToR.Destination is XYZExplicitDestination xyzR)
                            {
                                destInfo += $", Page {xyzR.PageNumber}";
                            }
                            line += destInfo;
                        }
                        else if (linkAnno.Action is GoToURIAction uri)
                        {
                            line += $"URI - {uri.URI}";
                        }
                        else
                        {
                            line += $"Other Action ({linkAnno.Action?.GetType().Name ?? "null"})";
                        }

                        reportLines.Add(line);
                    }
                }
            }
        }

        // Write the report to a plain‑text file
        try
        {
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Report generated: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}
