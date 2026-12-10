// Create PDF with Grouped Checkboxes and Set Default Selection
//
// Demonstrates how to generate a new PDF, add three checkbox form fields (OptionX, OptionY,
// OptionZ), set OptionY as checked by default, and save the document.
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
        const string outputPath = "OptionsXYZ.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form fields
            Page page = doc.Pages.Add();

            // Define common rectangle size for the checkboxes
            // (lower-left X, lower-left Y, upper-right X, upper-right Y)
            // Adjust Y coordinates to place them vertically spaced
            Aspose.Pdf.Rectangle rectX = new Aspose.Pdf.Rectangle(100, 700, 120, 720);
            Aspose.Pdf.Rectangle rectY = new Aspose.Pdf.Rectangle(100, 660, 120, 680);
            Aspose.Pdf.Rectangle rectZ = new Aspose.Pdf.Rectangle(100, 620, 120, 640);

            // Create CheckboxField for OptionX (unchecked)
            CheckboxField optionX = new CheckboxField(page, rectX);
            optionX.PartialName = "OptionX";
            optionX.Checked = false;
            doc.Form.Add(optionX);

            // Create CheckboxField for OptionY (checked)
            CheckboxField optionY = new CheckboxField(page, rectY);
            optionY.PartialName = "OptionY";
            optionY.Checked = true; // Mark this checkbox as selected
            doc.Form.Add(optionY);

            // Create CheckboxField for OptionZ (unchecked)
            CheckboxField optionZ = new CheckboxField(page, rectZ);
            optionZ.PartialName = "OptionZ";
            optionZ.Checked = false;
            doc.Form.Add(optionZ);

            // Save the PDF; Document.Save(string) writes PDF by default
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with grouped checkboxes saved to '{outputPath}'.");
    }
}