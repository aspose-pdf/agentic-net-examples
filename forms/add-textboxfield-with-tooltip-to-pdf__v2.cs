// Add TextBoxField with Tooltip to PDF
//
// Creates a new PDF, adds a TextBoxField named 'OrderID' with a tooltip and default value, and
// saves the document as OrderForm.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Output file path
        const string outputPath = "OrderForm.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            doc.Pages.Add();

            // Define the rectangle where the text box will appear
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 620);

            // Create the TextBoxField on page 1
            TextBoxField orderIdField = new TextBoxField(doc.Pages[1], rect);
            orderIdField.PartialName = "OrderID";          // Field name
            orderIdField.AlternateName = "Enter order ID"; // Tooltip (alternate name)
            orderIdField.Value = "ORD123";                // Default value

            // Add the field to the document's form collection
            doc.Form.Add(orderIdField);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with TextBoxField saved to '{outputPath}'.");
    }
}
