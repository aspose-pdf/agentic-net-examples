// Create Floating Box with Heading Using Tagged PDF
//
// Shows how to add a floating box that matches the page margins, insert a heading inside it using
// the tagged PDF API, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Headings), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;
using Aspose.Pdf.Tagged;
using Aspose.Pdf.LogicalStructure;

class Program
{
    static void Main()
    {
        const string outputPath = "FloatingBoxWithHeading.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Retrieve page dimensions and margins
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;
            double leftMargin = page.PageInfo.Margin.Left;
            double rightMargin = page.PageInfo.Margin.Right;
            double topMargin = page.PageInfo.Margin.Top;
            double bottomMargin = page.PageInfo.Margin.Bottom;

            // Define a rectangle that matches the page margins
            Aspose.Pdf.Rectangle marginRect = new Aspose.Pdf.Rectangle(
                leftMargin,
                bottomMargin,
                pageWidth - rightMargin,
                pageHeight - topMargin);

            // Create a square annotation that acts as a floating box covering the margin area
            SquareAnnotation floatingBox = new SquareAnnotation(page, marginRect);
            // Set border (requires the parent annotation in the constructor)
            floatingBox.Border = new Border(floatingBox) { Width = 1 };
            // Border colour (set on the annotation itself, not on Border)
            floatingBox.Color = Aspose.Pdf.Color.LightGray;
            // Light‑gray fill (interior colour)
            floatingBox.InteriorColor = Aspose.Pdf.Color.FromRgb(0.95, 0.95, 0.95);
            page.Annotations.Add(floatingBox);

            // Access the tagged content API
            ITaggedContent taggedContent = doc.TaggedContent;
            taggedContent.SetLanguage("en-US");
            taggedContent.SetTitle("Document with Floating Box Heading");

            // Root structure element
            StructureElement root = taggedContent.RootElement;

            // Create a heading element (HeaderElement) – prepend the number manually
            HeaderElement heading = taggedContent.CreateHeaderElement(1); // level 1 heading
            heading.SetText("1. Chapter 1 – Introduction");
            heading.StructureTextState.FontSize = 18f;
            heading.StructureTextState.FontStyle = FontStyles.Bold;

            // Append the heading to the root element
            root.AppendChild(heading);

            // Add visible text inside the floating box using a TextFragment (mirrors the tagged heading)
            TextFragment tf = new TextFragment("Chapter 1 – Introduction");
            tf.TextState.FontSize = 18;
            tf.TextState.FontStyle = FontStyles.Bold;
            tf.Position = new Position(leftMargin + 10, pageHeight - topMargin - 30);
            page.Paragraphs.Add(tf);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
