// Add Justified Disclaimer Field to PDF
//
// Loads an existing PDF, creates a multiline TextBox form field named "Disclaimer" at the top of
// the first page, sets its text alignment to justified, and saves the modified document as
// Disclaimer.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // for HorizontalAlignment enum

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Disclaimer.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define the rectangle for the disclaimer field (top of the first page)
        // Rectangle(llx, lly, urx, ury) – coordinates are in points
        Rectangle rect = new Rectangle(50, 750, 550, 800);

        // Create a multiline text box field named "Disclaimer"
        TextBoxField disclaimerField = new TextBoxField(doc.Pages[1], rect);
        disclaimerField.PartialName = "Disclaimer";
        disclaimerField.Multiline = true;
        // Set full justification using the correct alignment property
        disclaimerField.TextHorizontalAlignment = HorizontalAlignment.Justify;

        // Add the field to the document's form on page 1 (page numbers are 1‑based)
        doc.Form.Add(disclaimerField, 1);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Disclaimer PDF saved to '{outputPath}'.");
    }
}
