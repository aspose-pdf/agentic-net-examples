// Add Phone TextBox Form Field to PDF
//
// Demonstrates how to create a PDF document, add a TextBox form field named 'Phone' with a tooltip
// and default value, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            doc.Pages.Add();

            // Define the rectangle for the text box field (llx, lly, urx, ury)
            Rectangle fieldRect = new Rectangle(100, 700, 300, 730);

            // Create the TextBoxField on the first page
            TextBoxField phoneField = new TextBoxField(doc.Pages[1], fieldRect);
            phoneField.PartialName = "Phone";               // Field name
            phoneField.AlternateName = "Enter phone number"; // Tooltip (AlternateName)
            phoneField.Value = "+123456789";                // Default value

            // Add the field to the document's form collection
            doc.Form.Add(phoneField);

            // Save the PDF to the specified file
            doc.Save("PhoneForm.pdf");
        }
        Console.WriteLine("PhoneForm.pdf created successfully.");
    }
}