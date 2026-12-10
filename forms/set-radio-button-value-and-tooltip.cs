// Set Radio Button Value and Tooltip in PDF Form
//
// Loads a PDF form, selects the "CreditCard" option of a radio button field named "Method", adds a
// tooltip via the AlternateName property, and saves the updated document.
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
        const string inputPath = "PaymentForm.pdf";
        const string outputPath = "PaymentMethodSet.pdf";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file '{inputPath}' not found. Operation aborted.");
            return;
        }

        // Load the existing PDF containing the form
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the radio button field named "Method"
            RadioButtonField methodField = doc.Form["Method"] as RadioButtonField;

            if (methodField == null)
            {
                Console.WriteLine("Radio button field 'Method' not found in the document.");
            }
            else
            {
                // Find the option whose export value (or display name) is "CreditCard"
                int selectedIndex = -1;
                foreach (Option opt in methodField.Options)
                {
                    // Option.Value holds the export value, Option.Name holds the display text
                    if (opt.Value == "CreditCard" || opt.Name == "CreditCard")
                    {
                        selectedIndex = opt.Index; // Index is 1‑based
                        break;
                    }
                }

                // If the option exists, select it (1‑based index)
                if (selectedIndex > 0)
                {
                    methodField.Selected = selectedIndex;
                }
                else
                {
                    Console.WriteLine("Option 'CreditCard' not found in the 'Method' radio button.");
                }

                // Add a tooltip (alternate name) for accessibility
                methodField.AlternateName = "Select Credit Card as payment method";
            }

            // Save the modified PDF
            doc.Save(outputPath);
            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
    }
}
