// Add Terms TextBox Form Field to PDF
//
// Shows how to load an existing PDF, create a TextBox form field named "Terms" with Arial font, add
// it to the first page, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;   // DefaultAppearance, Border, etc.
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text;          // FontRepository if needed

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "TermsField.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        Document doc = new Document(inputPath);

        // Ensure the target page exists (page numbers are 1‑based)
        if (doc.Pages.Count < 1)
        {
            Console.Error.WriteLine("The source PDF does not contain any pages.");
            return;
        }
        Page page = doc.Pages[1];

        // Define the rectangle for the new text field (llx, lly, urx, ury)
        Aspose.Pdf.Rectangle fieldRect = new Aspose.Pdf.Rectangle(100, 500, 300, 530);

        // Create a text box field, set its name and default appearance (Arial, 12pt, black)
        TextBoxField termsField = new TextBoxField(page, fieldRect)
        {
            PartialName = "Terms"
        };
        // DefaultAppearance constructor accepts font name, size and colour
        termsField.DefaultAppearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Black);

        // Add the field to the document's form on page 1
        doc.Form.Add(termsField, 1);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"PDF with Terms field saved to '{outputPath}'.");
    }
}
