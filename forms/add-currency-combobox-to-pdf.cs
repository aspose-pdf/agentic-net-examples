// Add Currency ComboBox to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field with currency options, set a
// default value, and save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "CurrencyForm.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the position and size of the ComboBox (llx, lly, urx, ury)
            var rect = new Rectangle(100, 600, 200, 620);

            // Create the ComboBox field on the page
            var combo = new ComboBoxField(page, rect)
            {
                PartialName = "Currency"
            };

            // Add items to the ComboBox using AddOption (Choices property does not exist)
            combo.AddOption("USD");
            combo.AddOption("EUR");
            combo.AddOption("GBP");

            // Set the default selected value (must match one of the option values)
            combo.Value = "EUR";

            // Add the ComboBox to the document's form collection
            doc.Form.Add(combo);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ComboBox saved to '{outputPath}'.");
    }
}
