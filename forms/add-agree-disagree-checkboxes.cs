// Add Agree/Disagree Checkboxes to a PDF
//
// Demonstrates how to create a PDF, add two checkbox form fields (Agree and Disagree), pre‑check
// the Agree box, and save the document.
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
        const string outputPath = "AgreementCheckbox.pdf";

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to host the form fields
            Page page = doc.Pages.Add();

            // Create the 'Agree' checkbox, positioned at (100,700)-(120,720)
            Aspose.Pdf.Rectangle agreeRect = new Aspose.Pdf.Rectangle(100, 700, 120, 720);
            CheckboxField agreeField = new CheckboxField(page, agreeRect);
            agreeField.PartialName = "Agree";
            agreeField.Checked = true; // pre‑check this box
            doc.Form.Add(agreeField, 1); // add to page 1

            // Create the 'Disagree' checkbox, positioned below the first one
            Aspose.Pdf.Rectangle disagreeRect = new Aspose.Pdf.Rectangle(100, 650, 120, 670);
            CheckboxField disagreeField = new CheckboxField(page, disagreeRect);
            disagreeField.PartialName = "Disagree";
            disagreeField.Checked = false; // leave unchecked
            doc.Form.Add(disagreeField, 1); // add to page 1

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}