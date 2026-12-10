// Add a Checked Checkbox Form Field to a PDF
//
// Demonstrates how to create a new PDF document, add a checkbox form field named 'Subscribe', set
// it to checked, and save the file.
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
        const string outputPath = "SubscriptionForm.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a page to host the form field
            Page page = doc.Pages.Add();

            // Define the checkbox position (lower-left x, lower-left y, upper-right x, upper-right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 120, 720);

            // Create a checkbox field named "Subscribe" and set it to checked
            CheckboxField checkBox = new CheckboxField(page, rect)
            {
                PartialName = "Subscribe",
                Checked = true
            };

            // Add the checkbox to the document's form collection
            doc.Form.Add(checkBox);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}