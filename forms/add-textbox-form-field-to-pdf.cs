using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ProjectForm.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (Document doc = new Document())
        {
            // Add a blank page (form fields require a page to be placed on)
            Page page = doc.Pages.Add();

            // Define the rectangle where the text box will appear (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 300, 730);

            // Create a TextBoxField named "ProjectName" and set its tooltip (AlternateName)
            TextBoxField projectNameField = new TextBoxField(page, rect);
            projectNameField.PartialName = "ProjectName";
            projectNameField.AlternateName = "Enter project title"; // tooltip

            // Add the field to the document's form collection
            doc.Form.Add(projectNameField);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with form field saved to '{outputPath}'.");
    }
}
