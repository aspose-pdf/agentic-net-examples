// Create PDF with TextBox Form Field
//
// Demonstrates how to create a PDF document, add a TextBox form field with a tooltip and default
// value, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the field rectangle (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle fieldRect = new Aspose.Pdf.Rectangle(100, 600, 300, 620);

            // Create a TextBoxField on the page
            TextBoxField customerIdField = new TextBoxField(page, fieldRect);
            customerIdField.PartialName = "CustomerID";   // field name
            customerIdField.AlternateName = "Enter ID";   // tooltip shown to the user
            customerIdField.Value = "C001";               // default value

            // Add the field to the document's form collection
            doc.Form.Add(customerIdField);

            // Save the PDF to disk
            doc.Save("CustomerForm.pdf");
        }

        Console.WriteLine("CustomerForm.pdf has been created.");
    }
}
