// Extract Submit URLs from PDF Button Fields
//
// Loads a PDF, iterates over its form fields, and prints the full name and submission URL of any
// button field that has a SubmitFormAction attached.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all form fields in the document.
            foreach (Field field in doc.Form)
            {
                // Only button fields can have a SubmitFormAction.
                if (field is ButtonField button)
                {
                    // The SubmitFormAction is attached via the OnActivated property.
                    if (button.OnActivated is SubmitFormAction submitAction)
                    {
                        // Output the field's full name and its submission URL.
                        Console.WriteLine($"{button.FullName}: {submitAction.Url}");
                    }
                }
            }
        }
    }
}
