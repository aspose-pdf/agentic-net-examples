using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "CompanyForm.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the rectangle where the text box will appear (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 600, 300, 620);

            // Construct the TextBoxField and then assign its properties
            TextBoxField companyField = new TextBoxField(page, rect);
            companyField.PartialName = "Company";
            // Tooltip is set via the AlternateName property
            companyField.AlternateName = "Enter company name";
            // Set the default value of the field
            companyField.Value = "Acme Corp";

            // Add the field to the document's form collection
            doc.Form.Add(companyField);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with form field saved to '{outputPath}'.");
    }
}
