// Read Current Option of a PDF Form Field
//
// Binds a PDF form using Aspose.Pdf.Facades.Form, retrieves the current value of the "SurveyQ"
// field, and saves it to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormD.pdf";
        const string outputPath = "SurveyQCurrent.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF and retrieve the current value of the field "SurveyQ"
        // The Form facade provides GetField(string) to read a field's value.
        using (var form = new Form(pdfPath))
        {
            // Returns the field value as a string, or null if the field does not exist.
            string currentValue = form.GetField("SurveyQ");
            File.WriteAllText(outputPath, currentValue ?? string.Empty);
        }

        Console.WriteLine($"Current option saved to '{outputPath}'.");
    }
}
