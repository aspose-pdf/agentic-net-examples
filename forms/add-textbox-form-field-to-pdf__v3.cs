using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "NotesForm.pdf";

        // Create a new PDF document and add a page
        Document doc = new Document();
        Page page = doc.Pages.Add();

        // Create a TextBoxField on the page with the desired rectangle
        TextBoxField notesField = new TextBoxField(page, new Rectangle(100, 100, 300, 150))
        {
            PartialName = "Notes",
            // Tooltip is set via AlternateName in Aspose.Pdf.Forms
            AlternateName = "Enter notes",
            Value = "N/A"
        };

        // Add the field to the document's AcroForm
        doc.Form.Add(notesField);

        // Save the PDF
        doc.Save(outputPath);
        Console.WriteLine($"PDF with TextBoxField saved to '{outputPath}'.");
    }
}
