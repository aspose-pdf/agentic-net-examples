// Add Accessible Table of Contents to PDF
//
// Shows how to insert a visual Table of Contents page, create a tagged structure tree with
// hierarchical headings, and save the PDF for accessibility using Aspose.Pdf.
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

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Set language and title for accessibility (write‑only setters)
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle(Path.GetFileNameWithoutExtension(inputPath));

            // -----------------------------------------------------------------
            // 1. Create a new page that will hold the visual Table of Contents
            // -----------------------------------------------------------------
            Page tocPage = doc.Pages.Add(); // adds as the last page
            // Simple margin for readability
            tocPage.PageInfo.Margin = new MarginInfo { Top = 20, Bottom = 20, Left = 20, Right = 20 };

            // Add a heading text fragment to the page
            TextFragment tocHeader = new TextFragment("Table of Contents")
            {
                TextState = { FontSize = 20, FontStyle = FontStyles.Bold }
            };
            tocPage.Paragraphs.Add(tocHeader);

            // -----------------------------------------------------------------
            // 2. Build the logical structure for the TOC
            // -----------------------------------------------------------------
            // Root element of the tagged structure tree
            var root = taggedContent.RootElement;

            // Create a container (Div) for the TOC entries
            DivElement tocDiv = taggedContent.CreateDivElement();
            // Use ActualText to set the visible text of the Div element (DivElement has no SetText method)
            tocDiv.ActualText = "Table of Contents";
            root.AppendChild(tocDiv); // attach to the document's root

            // Example hierarchical headings
            // Level 1 heading
            HeaderElement h1 = taggedContent.CreateHeaderElement(1);
            h1.ActualText = "Chapter 1 – Introduction";
            tocDiv.AppendChild(h1);

            // Level 2 heading under Chapter 1
            HeaderElement h2 = taggedContent.CreateHeaderElement(2);
            h2.ActualText = "1.1 Overview";
            tocDiv.AppendChild(h2);

            // Level 2 heading under Chapter 1
            HeaderElement h2b = taggedContent.CreateHeaderElement(2);
            h2b.ActualText = "1.2 Scope";
            tocDiv.AppendChild(h2b);

            // Level 1 heading for Chapter 2
            HeaderElement h1b = taggedContent.CreateHeaderElement(1);
            h1b.ActualText = "Chapter 2 – Methodology";
            tocDiv.AppendChild(h1b);

            // Level 2 heading under Chapter 2
            HeaderElement h2c = taggedContent.CreateHeaderElement(2);
            h2c.ActualText = "2.1 Data Collection";
            tocDiv.AppendChild(h2c);

            // -----------------------------------------------------------------
            // 3. Save the modified PDF (no PreSave call required)
            // -----------------------------------------------------------------
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with accessible Table of Contents saved to '{outputPath}'.");
    }
}
