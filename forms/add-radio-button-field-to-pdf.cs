// Add Radio Button Field to PDF
//
// Demonstrates how to create a PDF document, add a radio‑button form field with "Free" and
// "Premium" options, set a default selection, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "SubscriptionChoice.pdf";

        using (Document doc = new Document())
        {
            // Add a blank page that will host the radio‑button group
            Page page = doc.Pages.Add();

            // Create the radio‑button field (the group)
            RadioButtonField subscription = new RadioButtonField(page);
            subscription.PartialName = "Subscription"; // field name

            // Define the visual rectangle for each option
            var freeRect = new Rectangle(100, 700, 120, 720);
            var premiumRect = new Rectangle(100, 660, 150, 680);

            // Add the selectable options – use AddOption, not Options.Add
            subscription.AddOption("Free", freeRect);
            subscription.AddOption("Premium", premiumRect);

            // Set the default selected option (1‑based index, 1 = first option)
            subscription.Selected = 1;

            // Add the field to the document's form collection
            doc.Form.Add(subscription);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
