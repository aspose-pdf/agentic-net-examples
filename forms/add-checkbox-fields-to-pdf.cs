// Add Checkbox Fields to PDF and Set Default Selection
//
// Demonstrates how to create a PDF, add multiple checkbox form fields with labels, set one checkbox
// as checked, and save the document using Aspose.PDF for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "GroupedOptions.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Define positions for the three checkboxes (left, bottom, right, top)
            // Adjust coordinates as needed; PDF units are points (1/72 inch)
            Rectangle rect1 = new Rectangle(50, 750, 70, 770);
            Rectangle rect2 = new Rectangle(50, 700, 70, 720);
            Rectangle rect3 = new Rectangle(50, 650, 70, 670);

            // Create three independent checkbox fields (constructor takes page and rectangle only)
            CheckboxField cb1 = new CheckboxField(page, rect1);
            cb1.PartialName = "Option1";
            CheckboxField cb2 = new CheckboxField(page, rect2);
            cb2.PartialName = "Option2";
            CheckboxField cb3 = new CheckboxField(page, rect3);
            cb3.PartialName = "Option3";

            // Add the checkboxes to the document's form
            doc.Form.Add(cb1);
            doc.Form.Add(cb2);
            doc.Form.Add(cb3);

            // Check only the second option
            cb2.Checked = true;

            // Add textual labels next to each checkbox for clarity
            TextFragment label1 = new TextFragment("Option1")
            {
                Position = new Position(80, 755)
            };
            page.Paragraphs.Add(label1);

            TextFragment label2 = new TextFragment("Option2")
            {
                Position = new Position(80, 705)
            };
            page.Paragraphs.Add(label2);

            TextFragment label3 = new TextFragment("Option3")
            {
                Position = new Position(80, 655)
            };
            page.Paragraphs.Add(label3);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
