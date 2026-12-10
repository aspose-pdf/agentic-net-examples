// Add TextBoxField with Tooltip to PDF
//
// Creates a new PDF document, adds a TextBoxField named 'ProjectID' with a tooltip and default
// value, and saves it as ProjectIDForm.pdf.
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
        const string outputPath = "ProjectIDForm.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the rectangle for the TextBoxField (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            // Construct the TextBoxField first
            TextBoxField projectIdField = new TextBoxField(page, rect);
            projectIdField.PartialName = "ProjectID";          // field name
            projectIdField.AlternateName = "Enter project ID"; // tooltip (tooltip is AlternateName)
            projectIdField.Value = "PRJ001";                 // default value

            // Add the field to the document's form (register it)
            doc.Form.Add(projectIdField, 1);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with TextBoxField saved to '{outputPath}'.");
    }
}
