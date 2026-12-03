using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "customer_form.pdf";

        // Ensure the output directory exists
        string outDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Define the rectangle for the text field (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 600, 300, 620);

            // Create the text box field and configure it
            TextBoxField txtField = new TextBoxField(page, rect);
            txtField.PartialName = "CustomerName"; // field name
            txtField.MaxLen = 20;                    // limit to 20 characters
            txtField.Value = string.Empty;           // initial empty value

            // Add the field to the document's AcroForm
            doc.Form.Add(txtField, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"AcroForm PDF created: {outputPath}");
    }
}
