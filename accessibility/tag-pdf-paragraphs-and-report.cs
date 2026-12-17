// Add Paragraph Tags to PDF Pages
//
// Demonstrates loading a PDF, accessing or creating its logical structure, extracting page text,
// tagging each page as a paragraph element, setting language metadata, and generating a tag‑change
// report.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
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
        const string reportPath = "tag_change_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        var reportLines = new List<string>();

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content (creates structure if missing)
                ITaggedContent taggedContent = doc.TaggedContent;
                taggedContent.SetLanguage("en-US");
                taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

                // Root element of the logical structure tree
                StructureElement root = taggedContent.RootElement;

                // Iterate over each page, extract its text, and create a paragraph tag
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Extract text from the current page
                    TextAbsorber absorber = new TextAbsorber();
                    page.Accept(absorber);
                    string pageText = absorber.Text?.Trim() ?? string.Empty;

                    // Create a paragraph element for the extracted text
                    ParagraphElement para = taggedContent.CreateParagraphElement();
                    para.SetText(pageText);
                    para.Language = "en-US";

                    // Append the paragraph to the root of the structure tree
                    root.AppendChild(para);

                    // Record the tagging action for the report
                    reportLines.Add($"Page {i}: Added Paragraph tag, text length = {pageText.Length}");
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            // Write the tag change report
            File.WriteAllLines(reportPath, reportLines);
            Console.WriteLine($"Tagged PDF saved to '{outputPath}'.");
            Console.WriteLine($"Tag change report written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}