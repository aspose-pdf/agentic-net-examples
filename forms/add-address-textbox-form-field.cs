// Add TextBox Form Field to PDF
//
// Demonstrates creating a PDF document, adding a TextBox form field named 'Address' with a tooltip
// and default value, and saving the file as AddressForm.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "AddressForm.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add a blank page (required for placing the form field)
            Page page = doc.Pages.Add();

            // Define the rectangle where the text box will appear (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 620);

            // Create the text box field
            TextBoxField addressField = new TextBoxField(page, rect);
            addressField.PartialName = "Address";                 // Field name
            addressField.AlternateName = "Enter street address"; // Tooltip (use AlternateName)
            addressField.Value = "123 Main St";                  // Default value

            // Add the field to the document's form collection
            doc.Form.Add(addressField);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with address field saved to '{outputPath}'.");
    }
}
