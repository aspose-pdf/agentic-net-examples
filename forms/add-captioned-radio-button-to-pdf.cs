// Add Captioned Radio Button to PDF Form
//
// Demonstrates creating a PDF, adding a radio button option with a visible caption using its widget
// annotation, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "CaptionedRadio.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define the rectangle for the radio button widget (lower‑left x/y, upper‑right x/y)
            Rectangle widgetRect = new Rectangle(100, 700, 120, 720);

            // Create a radio button option (widget) and give it a group name (PartialName)
            RadioButtonOptionField radioOption = new RadioButtonOptionField(page, widgetRect);
            radioOption.PartialName = "myRadio";          // group name
            radioOption.OptionName = "Option1";           // internal export value
            radioOption.Caption = new TextFragment("Option 1"); // visible caption (TextFragment required)

            // Optional styling of the widget
            radioOption.Border = new Border(radioOption) { Width = 1 };
            radioOption.Color = Aspose.Pdf.Color.LightGray;

            // Add the option (widget) to the document's form collection
            doc.Form.Add(radioOption, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
