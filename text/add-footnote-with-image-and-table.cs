// Add Footnote with Image and Table to PDF
//
// Demonstrates loading a PDF, creating a floating box as a footnote, and inserting a text fragment,
// an image, and a table into it before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string imagePath = "image.jpg";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdf))
        {
            // Choose the page where the footnote will be added (first page in this example).
            Page page = doc.Pages[1];

            // Create a floating box that will act as a footnote.
            // Width is the page width minus left/right margins; height is an arbitrary value that can contain the content.
            float leftMargin = (float)page.PageInfo.Margin.Left;
            float rightMargin = (float)page.PageInfo.Margin.Right;
            float boxWidth = (float)page.PageInfo.Width - leftMargin - rightMargin;
            float boxHeight = 150f; // enough for text, image and table

            // Position the box 20 points above the bottom margin.
            float bottomMargin = (float)page.PageInfo.Margin.Bottom;
            float topPosition = (float)page.PageInfo.Height - bottomMargin - boxHeight - 20f;

            var footnoteBox = new FloatingBox(boxWidth, boxHeight)
            {
                PositioningMode = ParagraphPositioningMode.Absolute,
                Left = leftMargin,
                Top = topPosition,
                BackgroundColor = Color.FromArgb(255, 255, 255) // optional white background
            };

            // Add introductory text.
            footnoteBox.Paragraphs.Add(new TextFragment("Footnote containing an image and a table:"));

            // Add the image.
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                var img = new Image
                {
                    ImageStream = imgStream,
                    // Adjust size as needed.
                    FixWidth = 100,
                    FixHeight = 100,
                    IsApplyResolution = true
                };
                footnoteBox.Paragraphs.Add(img);
            }

            // Create a simple table with two columns.
            var table = new Table { ColumnWidths = "150 150" };

            // Header row.
            Row header = table.Rows.Add();
            header.Cells.Add("Header 1");
            header.Cells.Add("Header 2");

            // Data row.
            Row data = table.Rows.Add();
            data.Cells.Add("Cell A");
            data.Cells.Add("Cell B");

            // Add the table to the footnote box.
            footnoteBox.Paragraphs.Add(table);

            // Attach the floating box to the page.
            page.Paragraphs.Add(footnoteBox);

            // Save the modified PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved with footnote to '{outputPdf}'.");
    }
}
