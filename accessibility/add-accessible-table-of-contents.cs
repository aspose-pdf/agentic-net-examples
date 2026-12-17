// Add Accessible Table of Contents to PDF
//
// Shows how to insert a new page, create a tagged Table of Contents using Div and Paragraph
// elements, set accessibility metadata, and save the PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;
using Aspose.Pdf.Text; // TextFragment and related text classes

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_toc.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF
        using (Document doc = new Document(inputPath))
        {
            // Insert a new page at the beginning for the Table of Contents
            Page tocPage = doc.Pages.Insert(1);
            // Add a visible title on the page (optional visual representation)
            TextFragment pageTitle = new TextFragment("Table of Contents");
            tocPage.Paragraphs.Add(pageTitle);

            // Access the tagged content API
            ITaggedContent taggedContent = doc.TaggedContent;
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // Root of the logical structure tree
            var root = taggedContent.RootElement;

            // Create a container (Div) for the TOC structure
            DivElement tocDiv = taggedContent.CreateDivElement();
            // Div itself cannot hold text directly – add a ParagraphElement for the title
            ParagraphElement divTitle = taggedContent.CreateParagraphElement();
            divTitle.SetText("Table of Contents");
            tocDiv.AppendChild(divTitle);
            root.AppendChild(tocDiv);

            // Define TOC entries (title and nested sub‑entries)
            string[] tocEntries = new[]
            {
                "1 Introduction",
                "2 Chapter One",
                "   2.1 Section A",
                "   2.2 Section B",
                "3 Conclusion"
            };

            // Add each entry as a paragraph element under the TOC container
            foreach (string entry in tocEntries)
            {
                ParagraphElement para = taggedContent.CreateParagraphElement();
                para.SetText(entry);
                tocDiv.AppendChild(para);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with accessible Table of Contents saved to '{outputPath}'.");
    }
}
