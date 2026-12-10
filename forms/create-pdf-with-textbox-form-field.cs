// Create PDF with TextBox Form Field
//
// Shows how to create a new PDF, add a TextBox form field named 'CustomerName' with the value
// 'Alice', apply basic styling, and save the document as CustomerForm.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.Drawing; // System.Drawing.Color for appearance properties
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Border, BorderStyle
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "CustomerForm.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Define the rectangle for the text box field (lower‑left x, lower‑y, upper‑right x, upper‑y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 630);

            // Construct the TextBoxField (name is set via PartialName after construction)
            TextBoxField txtField = new TextBoxField(page, rect);
            txtField.PartialName = "CustomerName"; // field name
            txtField.Value = "Alice";

            // ----- Visual styling (field decoration) -----
            // Background colour (System.Drawing.Color)
            txtField.Characteristics.Background = System.Drawing.Color.LightGray;
            // Border colour (System.Drawing.Color)
            txtField.Characteristics.Border = System.Drawing.Color.Black;
            // Border width and style – requires a Border object that receives the field as its parent
            txtField.Border = new Border(txtField) { Width = 1, Style = BorderStyle.Solid };
            // Default appearance (font, size, text colour) – uses System.Drawing.Color
            txtField.DefaultAppearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Add the field to the document's form collection
            doc.Form.Add(txtField);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
