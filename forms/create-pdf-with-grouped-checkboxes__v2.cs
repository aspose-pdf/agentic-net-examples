// Create PDF with Grouped Checkboxes and Labels
//
// Demonstrates how to generate a PDF, add multiple checkbox form fields, set their checked state,
// and add text labels using Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Text; // Added to resolve TextFragment type

class Program
{
    static void Main()
    {
        const string outputPath = "FeatureToggle.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to host the form fields
            Page page = doc.Pages.Add();

            // Define positions for the checkboxes (llx, lly, urx, ury)
            // Adjust coordinates as needed
            Rectangle rectA = new Rectangle(100, 700, 120, 720);
            Rectangle rectB = new Rectangle(100, 650, 120, 670);
            Rectangle rectC = new Rectangle(100, 600, 120, 620);

            // Create Checkbox for FeatureA and set it checked
            CheckboxField featureA = new CheckboxField(page, rectA);
            featureA.PartialName = "FeatureA";
            featureA.Checked = true;
            doc.Form.Add(featureA);

            // Create Checkbox for FeatureB (unchecked)
            CheckboxField featureB = new CheckboxField(page, rectB);
            featureB.PartialName = "FeatureB";
            featureB.Checked = false;
            doc.Form.Add(featureB);

            // Create Checkbox for FeatureC and set it checked
            CheckboxField featureC = new CheckboxField(page, rectC);
            featureC.PartialName = "FeatureC";
            featureC.Checked = true;
            doc.Form.Add(featureC);

            // Optionally add labels for visual clarity (using TextFragment)
            TextFragment labelA = new TextFragment("FeatureA");
            labelA.Position = new Position(130, 710);
            page.Paragraphs.Add(labelA);

            TextFragment labelB = new TextFragment("FeatureB");
            labelB.Position = new Position(130, 660);
            page.Paragraphs.Add(labelB);

            TextFragment labelC = new TextFragment("FeatureC");
            labelC.Position = new Position(130, 610);
            page.Paragraphs.Add(labelC);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with checkboxes saved to '{outputPath}'.");
    }
}
