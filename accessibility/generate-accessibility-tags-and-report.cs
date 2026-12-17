// Auto‑Tag PDF and Generate Tag Report
//
// Demonstrates how to enable Aspose.Pdf auto‑tagging, traverse the logical structure tree, create a
// detailed tag report, and save the tagged PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "tagged_output.pdf";
        const string reportPath = "tag_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Enable automatic tagging before loading the document
        AutoTaggingSettings.Default.EnableAutoTagging = true;

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content (auto‑tagging has already created the structure)
                ITaggedContent taggedContent = doc.TaggedContent;

                // Optional: set language and title for the tagged PDF
                taggedContent.SetLanguage("en-US");
                taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Root of the logical structure tree
                StructureElement root = taggedContent.RootElement;

                // Prepare data structures for the report
                var typeCounts = new Dictionary<string, int>();
                StringBuilder reportBuilder = new StringBuilder();

                // Recursive walk of the structure tree
                void Walk(StructureElement element, int depth)
                {
                    string indent = new string(' ', depth * 2);
                    string typeName = element.GetType().Name;
                    string actualText = element.ActualText ?? string.Empty;
                    string altText = element.AlternativeText ?? string.Empty;

                    // Update counts
                    if (typeCounts.ContainsKey(typeName))
                        typeCounts[typeName]++;
                    else
                        typeCounts[typeName] = 1;

                    // Append element info to the report
                    reportBuilder.AppendLine($"{indent}{typeName}: Text=\"{actualText}\" Alt=\"{altText}\"");

                    // Recurse into children
                    foreach (Element child in element.ChildElements)
                    {
                        if (child is StructureElement se)
                            Walk(se, depth + 1);
                    }
                }

                // Start traversal from the root
                Walk(root, 0);

                // Append summary statistics
                reportBuilder.AppendLine();
                reportBuilder.AppendLine("=== Tag Summary ===");
                foreach (var kvp in typeCounts)
                {
                    reportBuilder.AppendLine($"{kvp.Key}: {kvp.Value}");
                }

                // Write the report to a text file
                File.WriteAllText(reportPath, reportBuilder.ToString());
                Console.WriteLine($"Tag report written to '{reportPath}'.");

                // Save the (now tagged) PDF
                doc.Save(outputPath);
                Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}