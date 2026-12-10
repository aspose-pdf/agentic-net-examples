// Add Radio Button Field to PDF
//
// Shows how to create a PDF, add a radio button group named 'Payment' with options Cash, Card, and
// Online, set the default selection, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "PaymentOptions.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Create the radio button group (no rectangle in the constructor)
            RadioButtonField paymentField = new RadioButtonField(page)
            {
                PartialName = "Payment"
            };

            // Add the individual options with their own rectangles
            paymentField.AddOption("Cash",   new Rectangle(100, 730, 120, 750));
            paymentField.AddOption("Card",   new Rectangle(100, 710, 120, 730));
            paymentField.AddOption("Online", new Rectangle(100, 690, 120, 710));

            // Set the default selected option (1‑based index). "Card" is the second option → index 2
            paymentField.Selected = 2;

            // Add the radio button field to the document's form collection
            doc.Form.Add(paymentField);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with radio button saved to '{outputPath}'.");
    }
}
