// Add Radio Button Field to PDF
//
// Demonstrates how to create a PDF document, add a radio button group with three options, set a
// default selection, and save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "PrioritySelection.pdf";

        // Ensure the Document is disposed properly
        using (Document doc = new Document())
        {
            // Add a single page to host the form field
            Page page = doc.Pages.Add();

            // Create the radio button group field
            RadioButtonField priority = new RadioButtonField(page);
            priority.PartialName = "Priority";

            // Add the three options with their respective rectangles
            priority.AddOption("Low", new Rectangle(100, 700, 120, 720));
            priority.AddOption("Medium", new Rectangle(100, 680, 120, 700));
            priority.AddOption("High", new Rectangle(100, 660, 120, 680));

            // Set the default selected option (1‑based index, High is the 3rd option)
            priority.Selected = 3;

            // Add the field to the document's AcroForm collection
            doc.Form.Add(priority, 1);

            // Save the PDF to disk
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
