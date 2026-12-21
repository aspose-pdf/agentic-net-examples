// Create Tagged PDF with Span Element and Set Zoom OpenAction
//
// Demonstrates how to generate a PDF, add a tagged Span element using BDC, set the document's
// OpenAction to a 130% zoom on the first page, and save the result as a tagged PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for GoToAction and XYZExplicitDestination
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string outputPath = "TaggedZoomed.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Access the tagged content interface
            ITaggedContent taggedContent = doc.TaggedContent;

            // Optional: set language for the tagged PDF
            taggedContent.SetLanguage("en-US");

            // Get the root structure element
            StructureElement root = taggedContent.RootElement;

            // Create a Span element, set its text, and attach it to the root
            SpanElement span = taggedContent.CreateSpanElement();
            span.SetText("This is a tagged span using BDC.");
            root.AppendChild(span);

            // Set the document's OpenAction to zoom to 1.3 (130%) on the first page
            // Use the overload that accepts an XYZExplicitDestination directly
            doc.OpenAction = new GoToAction(new XYZExplicitDestination(page, 0, 0, 1.3));

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF with zoom saved to '{outputPath}'.");
    }
}
