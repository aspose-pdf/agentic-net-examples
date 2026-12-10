// Add Date TextBox Form Field to PDF
//
// Demonstrates how to create a new PDF, add a TextBox form field named "Date" with a tooltip, set
// its appearance, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // required for Border
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "DatedForm.pdf";

        // Create a new PDF document and ensure proper disposal
        using (var doc = new Document())
        {
            // Add a blank page (required for placing form fields)
            Page page = doc.Pages.Add();

            // Define the rectangle for the TextBoxField (llx, lly, urx, ury)
            var fieldRect = new Rectangle(100, 700, 250, 730);

            // Create the TextBoxField named "Date"
            var dateField = new TextBoxField(page, fieldRect);
            dateField.PartialName = "Date";
            // Tooltip is set via AlternateName
            dateField.AlternateName = "Enter date";

            // Set visual appearance
            // Background colour (System.Drawing.Color)
            dateField.Characteristics.Background = System.Drawing.Color.LightGray;
            // Border colour
            dateField.Characteristics.Border = System.Drawing.Color.Black;
            // Border width (requires the field as parent)
            dateField.Border = new Border(dateField) { Width = 1 };

            // Add the field to the document's form collection
            doc.Form.Add(dateField);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
