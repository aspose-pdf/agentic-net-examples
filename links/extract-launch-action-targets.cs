// Extract Launch Action Targets from PDF Link Annotations
//
// Loads a PDF, iterates through all pages to find LinkAnnotations with a LaunchAction, extracts the
// target file/path, and writes the list to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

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
        const string outputJsonPath = "launch_actions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                var launchTargets = new List<string>();

                // Pages are 1‑based; iterate accordingly
                for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
                {
                    Page page = pdfDoc.Pages[pageIndex];

                    // Iterate all annotations on the page
                    foreach (Annotation annotation in page.Annotations)
                    {
                        // We are interested only in LinkAnnotations
                        if (annotation is LinkAnnotation linkAnno && linkAnno.Action != null)
                        {
                            // Filter for LaunchAction and extract the target application/path
                            if (linkAnno.Action is LaunchAction launchAction)
                            {
                                // In Aspose.Pdf the target is exposed via the 'File' property of LaunchAction
                                string targetPath = launchAction.File;
                                if (!string.IsNullOrEmpty(targetPath))
                                {
                                    launchTargets.Add(targetPath);
                                }
                            }
                        }
                    }
                }

                // Serialize the list of target applications/paths to JSON
                string json = JsonSerializer.Serialize(launchTargets, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to the output file
                File.WriteAllText(outputJsonPath, json);

                Console.WriteLine($"Extracted {launchTargets.Count} launch targets to '{outputJsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
