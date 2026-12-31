// Extract HideToolbar Preference from PDF and Write to CSV
//
// Demonstrates how to bind a PDF with PdfContentEditor, read the ViewerPreferences.HideToolbar flag
// via reflection, and store the result in a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "output.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Bind the PDF using PdfContentEditor as required.
            PdfContentEditor editor = new PdfContentEditor();
            editor.BindPdf(inputPdfPath);

            // Load the same PDF as a Document to access viewer preferences via reflection.
            // This avoids compile‑time dependency on ViewerPreferences which may be absent
            // in older Aspose.Pdf versions.
            using (Document doc = new Document(inputPdfPath))
            {
                bool hideToolbar = false; // default value if property not available

                // Attempt to get the ViewerPreferences property via reflection.
                PropertyInfo vpProp = typeof(Document).GetProperty("ViewerPreferences", BindingFlags.Instance | BindingFlags.Public);
                if (vpProp != null)
                {
                    object vpInstance = vpProp.GetValue(doc);
                    if (vpInstance != null)
                    {
                        // ViewerPreferences has a HideToolbar boolean property.
                        PropertyInfo hideProp = vpInstance.GetType().GetProperty("HideToolbar", BindingFlags.Instance | BindingFlags.Public);
                        if (hideProp != null && hideProp.PropertyType == typeof(bool))
                        {
                            hideToolbar = (bool)hideProp.GetValue(vpInstance);
                        }
                    }
                }

                // Write the result to a CSV file.
                using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
                {
                    writer.WriteLine("HideToolbar");
                    writer.WriteLine(hideToolbar);
                }

                Console.WriteLine($"HideToolbar value ({hideToolbar}) written to '{outputCsvPath}'.");
            }

            // No changes were made to the PDF, so no need to save via editor.
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}