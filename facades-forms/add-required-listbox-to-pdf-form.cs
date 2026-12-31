// Add Required ListBox Field to PDF Form
//
// Shows how to open an existing PDF, add a required ListBox form field named "Country" on the first
// page, populate its options, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "registration_form_v1.pdf";
        const string outputPath = "required_country.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document.
        Document doc = new Document(inputPath);

        // Define the rectangle where the ListBox will appear on page 1.
        // Rectangle constructor: lower‑left X, lower‑left Y, upper‑right X, upper‑right Y.
        Rectangle rect = new Rectangle(100, 600, 300, 650);

        // Create a ListBox field named "Country".
        ListBoxField countryField = new ListBoxField(doc.Pages[1], rect);
        countryField.PartialName = "Country";
        countryField.Required = true; // Mark the field as required.

        // Populate the ListBox options using AddOption (Items does not exist).
        countryField.AddOption("USA");
        countryField.AddOption("Canada");
        countryField.AddOption("UK");
        countryField.AddOption("Australia");

        // Add the field to the document's form on page 1.
        doc.Form.Add(countryField, 1);

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Form with required ListBox saved to '{outputPath}'.");
    }
}
