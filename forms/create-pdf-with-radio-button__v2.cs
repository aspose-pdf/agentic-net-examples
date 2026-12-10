// Create PDF with Radio Button Form Field
//
// Shows how to generate a PDF, add a radio button field named 'Status' with 'Open' and 'Closed'
// options, set the default selection, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Output file path
        const string outputPath = "StatusForm.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page (required for placing the form field)
            Page page = doc.Pages.Add();

            // Create the radio button field named "Status"
            RadioButtonField statusField = new RadioButtonField(page)
            {
                PartialName = "Status"
            };

            // Define rectangles for each option (position and size)
            // Open option rectangle
            Aspose.Pdf.Rectangle openRect = new Aspose.Pdf.Rectangle(100, 700, 150, 720);
            // Closed option rectangle
            Aspose.Pdf.Rectangle closedRect = new Aspose.Pdf.Rectangle(100, 660, 150, 680);

            // Add the two options to the radio button group
            statusField.AddOption("Open", openRect);
            statusField.AddOption("Closed", closedRect);

            // Set default selected option (1‑based index, 1 = first option added)
            statusField.Selected = 1; // selects "Open"

            // Add the field to the document's form collection
            doc.Form.Add(statusField);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with radio button saved to '{outputPath}'.");
    }
}
