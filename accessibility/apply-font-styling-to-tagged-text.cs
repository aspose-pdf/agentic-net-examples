// Apply Font Styling to a Tagged Paragraph in PDF
//
// Loads a PDF, enables tagged content if necessary, finds the first paragraph element, and sets its
// font, size, style, and color using StructureTextState before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "styled_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has a tagged structure; enable auto‑tagging if needed
                if (doc.TaggedContent == null)
                {
                    // Auto‑tagging can be enabled globally; after loading the document the TaggedContent instance will be created
                    AutoTaggingSettings.Default.EnableAutoTagging = true;
                }

                // Work with the tagged content API (no IsTagged property exists)
                ITaggedContent tagged = doc.TaggedContent;
                tagged.SetLanguage("en-US");

                // Access the root structure element
                StructureElement root = tagged.RootElement;

                // Find the first paragraph element in the structure tree
                var paragraphs = root.FindElements<ParagraphElement>(true);
                if (paragraphs.Count > 0)
                {
                    ParagraphElement para = paragraphs[0];

                    // Apply styling via the read‑only StructureTextState property (members are settable)
                    para.StructureTextState.Font = FontRepository.FindFont("Arial");
                    para.StructureTextState.FontSize = 14f;
                    para.StructureTextState.FontStyle = FontStyles.Bold | FontStyles.Italic;
                    para.StructureTextState.ForegroundColor = Color.FromRgb(0, 0, 255); // Blue
                }
                else
                {
                    Console.WriteLine("No paragraph elements found to style.");
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Styled PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
