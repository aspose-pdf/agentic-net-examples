// Add Radio Button Field to PDF Form
//
// Demonstrates creating a PDF, adding a radio‑button group named 'Priority' with High, Medium, and
// Low options, setting the default selection, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "PriorityForm.pdf";

        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Create a radio‑button group. The constructor accepts only a Page (or Document).
            RadioButtonField priorityField = new RadioButtonField(page);
            priorityField.PartialName = "Priority";

            // Add the three options. Use AddOption – a rectangle can be supplied, but the simple overload is enough.
            priorityField.AddOption("High");
            priorityField.AddOption("Medium");
            priorityField.AddOption("Low");

            // Set the default selected option. Selected is 1‑based, so "Medium" (second option) = 2.
            priorityField.Selected = 2;

            // Register the field with the document's AcroForm collection.
            doc.Form.Add(priorityField, 1);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with radio button saved to '{outputPath}'.");
    }
}
