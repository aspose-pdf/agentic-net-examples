// Add Accessible Table of Contents to Tagged PDF
//
// Demonstrates how to generate a PDF with an accessible Table of Contents by traversing the tagged
// structure tree, creating logical TOC elements, and adding visible text on a new page.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output_with_toc.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF
            using (Document doc = new Document(inputPath))
            {
                // Access tagged content (document must be tagged)
                ITaggedContent taggedContent = doc.TaggedContent;

                // Find all heading elements (HeaderElement) in the structure tree
                StructureElement root = taggedContent.RootElement;
                var headings = root.FindElements<HeaderElement>(true);

                // Add a new page that will contain the Table of Contents
                Page tocPage = doc.Pages.Add();

                // Create a Div element to hold the TOC entries in the logical structure
                DivElement tocDiv = taggedContent.CreateDivElement();
                tocDiv.AlternativeText = "Table of Contents";
                root.AppendChild(tocDiv); // attach to the document root

                // Positioning variables for visible text on the TOC page
                double startX = 50;
                double startY = 800;
                double lineHeight = 20;
                int lineIndex = 0;

                // Iterate over each heading and create a TOC entry
                foreach (HeaderElement heading in headings)
                {
                    string headingText = heading.ActualText ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(headingText))
                        continue;

                    // Create a Paragraph element in the structure tree for accessibility
                    ParagraphElement para = taggedContent.CreateParagraphElement();
                    para.SetText(headingText);
                    tocDiv.AppendChild(para);

                    // Add visible text to the TOC page
                    TextFragment tf = new TextFragment(headingText);
                    tf.Position = new Position(startX, startY - lineHeight * lineIndex);
                    tf.TextState.FontSize = 12;
                    tocPage.Paragraphs.Add(tf);

                    lineIndex++;
                }

                // Save the modified PDF
                doc.Save(outputPath);
                Console.WriteLine($"PDF with Table of Contents saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}