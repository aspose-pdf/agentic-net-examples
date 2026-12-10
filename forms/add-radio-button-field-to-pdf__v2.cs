// Add Radio Button Field to PDF
//
// Demonstrates how to create a PDF document, add a radio button form field with "Positive" and
// "Negative" options, set a default selection, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "FeedbackRadio.pdf";

        // Create a new PDF document
        Document doc = new Document();
        // Add a blank page
        Page page = doc.Pages.Add();

        // Create the radio button field (group) on the page
        RadioButtonField feedbackRadio = new RadioButtonField(page);
        feedbackRadio.PartialName = "Feedback";

        // Add the "Positive" option
        feedbackRadio.AddOption("Positive", new Rectangle(110, 720, 130, 740));

        // Add the "Negative" option
        feedbackRadio.AddOption("Negative", new Rectangle(110, 690, 130, 710));

        // Set default selected option (1‑based index). 1 = "Positive"
        feedbackRadio.Selected = 1;

        // Add the field to the document's form collection (page 1)
        doc.Form.Add(feedbackRadio, 1);

        // Save the PDF
        doc.Save(outputPath);

        Console.WriteLine($"PDF with radio button saved to '{outputPath}'.");
    }
}
