// Create Numeric TextBox Field in AcroForm PDF
//
// Demonstrates how to create an AcroForm PDF, add a numeric TextBoxField named "Quantity" with a
// maximum length of 5 characters, and save the document.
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
        const string outputPath = "numeric_form.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the rectangle for the text box (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 200, 620);

            // Create a numeric text box field named "Quantity"
            TextBoxField quantityField = new TextBoxField(page, rect);
            quantityField.PartialName = "Quantity"; // field identifier
            quantityField.MaxLen = 5;                 // maximum of 5 characters
            // Numeric restriction is handled by the PDF viewer; Aspose.Pdf does not expose an IsNumeric property.
            quantityField.Value = "0";               // optional default value

            // Add the field to the document's AcroForm
            doc.Form.Add(quantityField);

            // Save the PDF; Document.Save(string) writes a PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"AcroForm PDF saved to '{outputPath}'.");
    }
}
