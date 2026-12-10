// Create PDF with Checkbox Form Fields
//
// Demonstrates how to generate a PDF, add grouped checkbox fields (OptionA, OptionB, OptionC), set
// the checked state for specific options, and save the document.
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
        const string outputPath = "FeatureSelection.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to host the checkboxes
            Page page = doc.Pages.Add();

            // Define common dimensions for the checkboxes
            const double boxWidth = 15;
            const double boxHeight = 15;
            double startX = 50;
            double startY = 750;
            double verticalSpacing = 30;

            // Helper to create a checkbox field with a label
            void AddCheckbox(string name, double posY, bool isChecked)
            {
                // Rectangle for the checkbox appearance
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(startX, posY, startX + boxWidth, posY + boxHeight);

                // Create the checkbox field and set its properties
                CheckboxField chk = new CheckboxField(page, rect)
                {
                    PartialName = name,
                    Checked = isChecked
                };

                // Add the checkbox to the document's form collection
                doc.Form.Add(chk);

                // Add a textual label next to the checkbox
                TextFragment label = new TextFragment(name)
                {
                    // Position the label slightly to the right of the checkbox
                    Position = new Position(startX + boxWidth + 5, posY + 2)
                };
                page.Paragraphs.Add(label);
            }

            // Add three checkboxes: OptionA (unchecked), OptionB (checked), OptionC (checked)
            AddCheckbox("OptionA", startY, false);
            AddCheckbox("OptionB", startY - verticalSpacing, true);
            AddCheckbox("OptionC", startY - 2 * verticalSpacing, true);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}