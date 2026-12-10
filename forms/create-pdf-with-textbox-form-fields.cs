// Create PDF with TextBox Form Fields
//
// Shows how to create a new PDF document, add TextBox form fields for address and phone, and save
// the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ContactInfo.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required for placing form fields)
            Page page = doc.Pages.Add();

            // Create the 'Address' textbox field
            TextBoxField addressField = new TextBoxField(
                page,
                new Aspose.Pdf.Rectangle(100, 700, 300, 730) // llx, lly, urx, ury
            );
            addressField.PartialName = "Address";
            addressField.Value = "123 Main St, Anytown";
            doc.Form.Add(addressField); // Add to the document's form collection

            // Create the 'Phone' textbox field
            TextBoxField phoneField = new TextBoxField(
                page,
                new Aspose.Pdf.Rectangle(100, 650, 300, 680)
            );
            phoneField.PartialName = "Phone";
            phoneField.Value = "(555) 123-4567";
            doc.Form.Add(phoneField);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}