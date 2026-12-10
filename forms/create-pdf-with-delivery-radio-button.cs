// Create PDF with Delivery Radio Button Options
//
// Demonstrates how to generate a PDF, add a radio button field named 'Delivery' with 'Standard' and
// 'Overnight' options, set a default selection, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "DeliveryOptions2.pdf";

        // Ensure the Document is disposed properly
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a radio button group named "Delivery"
            RadioButtonField delivery = new RadioButtonField(page);
            delivery.PartialName = "Delivery";

            // Add the two options with their widget rectangles
            delivery.AddOption("Standard", new Rectangle(100, 600, 200, 620));
            delivery.AddOption("Overnight", new Rectangle(100, 560, 200, 580));

            // Set the default selected option (1‑based index, 1 = Standard)
            delivery.Selected = 1;

            // Add the field to the document's form collection
            doc.Form.Add(delivery, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
