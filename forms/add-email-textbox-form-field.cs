// Add Email TextBox Form Field to PDF
//
// Shows how to create a new PDF, insert a TextBox form field named 'Email' with a tooltip, and save
// the document as EmailForm.pdf using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // Required for AlternateName (tooltip)

class Program
{
    static void Main()
    {
        const string outputPath = "EmailForm.pdf";

        // Ensure the Document is disposed properly
        using (Document doc = new Document())
        {
            // Add a blank page where the form field will be placed
            Page page = doc.Pages.Add();

            // Define the rectangle for the textbox (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle fieldRect = new Aspose.Pdf.Rectangle(100, 600, 300, 560);

            // Create the textbox form field
            TextBoxField emailField = new TextBoxField(page, fieldRect);
            emailField.PartialName = "Email";                     // field name
            emailField.AlternateName = "Enter email address";    // tooltip (use AlternateName)

            // Add the field to the document's form collection
            doc.Form.Add(emailField);

            // Save the PDF to disk
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Email textbox saved to '{outputPath}'.");
    }
}
