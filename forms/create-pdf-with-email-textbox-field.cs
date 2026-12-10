// Create PDF with Email TextBox Form Field
//
// Shows how to generate a PDF, add a TextBoxField named 'Email' with a tooltip and default value,
// and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "EmailEntry.pdf";

        // Create a new PDF document inside a using block for proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Define the rectangle where the text box will appear (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 700, 300, 730);

            // Create a TextBoxField form field
            TextBoxField emailField = new TextBoxField(page, rect);
            emailField.PartialName = "Email";               // Field name
            emailField.AlternateName = "Enter email";       // Tooltip (use AlternateName)
            emailField.Value = "user@example.com";          // Default value

            // Add the field to the document's form collection (this also adds it to the page annotations)
            doc.Form.Add(emailField, 1);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Email TextBoxField saved to '{outputPath}'.");
    }
}
