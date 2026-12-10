// Create PDF with Radio Button Field
//
// Shows how to generate a PDF, add a radio button group named 'Delivery' with 'Standard' and
// 'Express' options, set the default selection, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string outputPath = "DeliveryOptions.pdf";

        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field.
            Page page = doc.Pages.Add();

            // Create the radio button group field.
            RadioButtonField deliveryField = new RadioButtonField(page)
            {
                PartialName = "Delivery" // Field name used in form data.
            };

            // Add the two options. The rectangle defines the visual button location.
            deliveryField.AddOption("Standard", new Rectangle(110, 610, 120, 620));
            deliveryField.AddOption("Express", new Rectangle(110, 590, 120, 600));

            // Set the default selected option (1‑based index). "Standard" is first.
            deliveryField.Selected = 1;

            // Add the field to the document's AcroForm collection.
            doc.Form.Add(deliveryField, 1);

            // Save the PDF to the specified file.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with radio button saved to '{outputPath}'.");
    }
}
