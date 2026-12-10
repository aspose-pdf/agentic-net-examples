// Create PDF with Payment Method Radio Buttons
//
// Demonstrates how to create a PDF, add a radio button field with multiple options, set a default
// selection, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "PaymentForm.pdf";

        // Create a new PDF document and add a blank page.
        Document doc = new Document();
        Page page = doc.Pages.Add();

        // Create a radio button field named "PaymentMethod".
        RadioButtonField paymentMethod = new RadioButtonField(page);
        paymentMethod.PartialName = "PaymentMethod";

        // Add options with their visual rectangles.
        paymentMethod.AddOption("Credit", new Rectangle(100, 700, 120, 720));
        paymentMethod.AddOption("PayPal", new Rectangle(100, 660, 120, 680));
        paymentMethod.AddOption("Cash",   new Rectangle(100, 620, 120, 640));

        // Set the default selected option (1‑based index; Credit is first).
        paymentMethod.Selected = 1;

        // Add the radio button field to the document's form.
        doc.Form.Add(paymentMethod);

        // Save the PDF.
        doc.Save(outputPath);

        Console.WriteLine($"PDF with radio button saved to '{outputPath}'.");
    }
}