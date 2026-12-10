// Set Radio Button Value in PDF Form
//
// Demonstrates loading a PDF, locating a RadioButtonField named 'TravelMode', setting its value to
// 'Air', and saving the modified document.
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
        const string inputPath = "TravelForm.pdf";
        const string outputPath = "TravelModeAir.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document within a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the radio button field named "TravelMode"
            RadioButtonField travelMode = doc.Form["TravelMode"] as RadioButtonField;
            if (travelMode == null)
            {
                Console.Error.WriteLine("RadioButtonField 'TravelMode' not found.");
                return;
            }

            // Set the selected value to "Air"
            travelMode.Value = "Air";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}