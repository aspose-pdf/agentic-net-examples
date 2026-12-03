using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormG.pdf";
        const string outputPath = "FormGUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Retrieve the radio button field named "Choice"
            RadioButtonField radio = pdfDoc.Form["Choice"] as RadioButtonField;
            if (radio == null)
            {
                Console.Error.WriteLine("RadioButtonField 'Choice' not found.");
                return;
            }

            // Set the selected value to "Yes"
            radio.Value = "Yes";

            // Add a tooltip via the AlternateName property
            radio.AlternateName = "Select Yes option";

            // Save the modified PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}