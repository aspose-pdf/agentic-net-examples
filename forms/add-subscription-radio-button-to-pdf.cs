// Add Subscription Radio Button Group to PDF
//
// Demonstrates creating a PDF, adding a radio button field with three subscription options, setting
// a default selection, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "SubscriptionChoices.pdf";

        // Document lifecycle must be wrapped in a using block
        using (Document doc = new Document())
        {
            // Add a single page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Add a label for the radio button group
            TextFragment label = new TextFragment("Select Subscription:");
            label.Position = new Position(50, 750);
            page.Paragraphs.Add(label);

            // Define rectangles for each radio button option
            Aspose.Pdf.Rectangle rectBasic      = new Aspose.Pdf.Rectangle(50, 720, 70, 740);
            Aspose.Pdf.Rectangle rectPremium    = new Aspose.Pdf.Rectangle(50, 690, 70, 710);
            Aspose.Pdf.Rectangle rectEnterprise = new Aspose.Pdf.Rectangle(50, 660, 70, 680);

            // Create the radio button field (constructor takes only the page)
            RadioButtonField subscription = new RadioButtonField(page);
            subscription.PartialName = "Subscription";

            // Add the three options with their visual rectangles
            subscription.AddOption("Basic",      rectBasic);
            subscription.AddOption("Premium",    rectPremium);
            subscription.AddOption("Enterprise", rectEnterprise);

            // Set the default selected option (1‑based index; Premium is the second option)
            subscription.Selected = 2;

            // Add the field to the document's form collection
            doc.Form.Add(subscription);

            // Add textual labels next to each radio button
            page.Paragraphs.Add(new TextFragment("Basic")      { Position = new Position(80, 730) });
            page.Paragraphs.Add(new TextFragment("Premium")    { Position = new Position(80, 700) });
            page.Paragraphs.Add(new TextFragment("Enterprise") { Position = new Position(80, 670) });

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
