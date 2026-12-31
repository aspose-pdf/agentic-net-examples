// Add Summary TextBox Field to PDF Page 2
//
// Shows how to load an existing PDF, create a TextBox form field on page 2, set its appearance and
// value, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // Required for DefaultAppearance

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SummaryAdded.pdf";
        const string summaryText = "This is the summary text that will appear in the Summary field.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing PDF document.
            Document pdfDoc = new Document(inputPath);

            // Define the rectangle for the new text box field (coordinates in points).
            // Rectangle(left, bottom, right, top)
            Rectangle fieldRect = new Rectangle(100, 500, 300, 550);

            // Create a TextBoxField on page 2.
            TextBoxField summaryField = new TextBoxField(pdfDoc.Pages[2], fieldRect);
            summaryField.PartialName = "Summary";
            summaryField.Value = summaryText;

            // Set appearance – FontSize and TextAlignment are not direct members.
            // Use DefaultAppearance for font name, size and colour.
            summaryField.DefaultAppearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
            // Horizontal text alignment is set via TextHorizontalAlignment.
            summaryField.TextHorizontalAlignment = Aspose.Pdf.HorizontalAlignment.Center;

            // Add the field to the document's form (page numbers are 1‑based).
            pdfDoc.Form.Add(summaryField, 2);

            // Save the modified PDF.
            pdfDoc.Save(outputPath);

            Console.WriteLine($"Summary field added and PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}