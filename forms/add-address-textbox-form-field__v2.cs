// Add Address TextBox Form Field to PDF
//
// Demonstrates how to create a new PDF, add a TextBox form field named 'Address' with a tooltip and
// default value, and save the document.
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
        const string outputPath = "AddressForm2.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required before placing a form field)
            Page page = doc.Pages.Add();

            // Define the rectangle where the text box will appear (llx, lly, urx, ury)
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 620);

            // Create the TextBoxField with the specified rectangle on the page
            TextBoxField addressField = new TextBoxField(page, rect);
            addressField.PartialName = "Address";          // Field name
            addressField.AlternateName = "Enter address"; // Tooltip (use AlternateName)
            addressField.Value = "456 Oak St";            // Default value

            // Add the field to the document's form collection
            doc.Form.Add(addressField);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with address field saved to '{outputPath}'.");
    }
}
