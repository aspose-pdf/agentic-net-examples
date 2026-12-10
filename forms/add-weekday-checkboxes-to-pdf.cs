// Add Weekday Checkbox Fields to PDF
//
// Demonstrates creating a PDF document, adding grouped checkbox form fields for Monday, Tuesday and
// Wednesday, setting their checked states, and saving the file.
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
        const string outputPath = "WeekDays.pdf";

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Define positions for the three checkboxes
            // Rectangle(llx, lly, urx, ury) – coordinates are in points
            Aspose.Pdf.Rectangle rectMon = new Aspose.Pdf.Rectangle(50, 750, 70, 770);
            Aspose.Pdf.Rectangle rectTue = new Aspose.Pdf.Rectangle(50, 720, 70, 740);
            Aspose.Pdf.Rectangle rectWed = new Aspose.Pdf.Rectangle(50, 690, 70, 710);

            // Create Monday checkbox, set name and checked state, add to form on page 1
            CheckboxField dayMon = new CheckboxField(page, rectMon);
            dayMon.PartialName = "DayMon";
            dayMon.Checked = true;               // Monday is checked
            doc.Form.Add(dayMon, 1);

            // Create Tuesday checkbox, unchecked
            CheckboxField dayTue = new CheckboxField(page, rectTue);
            dayTue.PartialName = "DayTue";
            dayTue.Checked = false;              // Tuesday is unchecked
            doc.Form.Add(dayTue, 1);

            // Create Wednesday checkbox, set as checked
            CheckboxField dayWed = new CheckboxField(page, rectWed);
            dayWed.PartialName = "DayWed";
            dayWed.Checked = true;               // Wednesday is checked
            doc.Form.Add(dayWed, 1);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with grouped checkboxes saved to '{outputPath}'.");
    }
}