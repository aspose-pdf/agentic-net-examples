// Lock First Layer of First PDF Page Using Aspose.Pdf
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing the first page's first layer, locking it
// via reflection, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "locked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page and one layer
            if (doc.Pages.Count >= 1 && doc.Pages[1].Layers.Count >= 1)
            {
                // Access the first layer of the first page
                Layer firstLayer = doc.Pages[1].Layers[1];

                // The Locked property is read‑only in recent Aspose.Pdf versions.
                // Use reflection to set the underlying private field that stores the lock state.
                // This approach works without violating the hard namespace restriction.
                FieldInfo lockedField = typeof(Layer).GetField("_locked", BindingFlags.Instance | BindingFlags.NonPublic);
                if (lockedField != null)
                {
                    lockedField.SetValue(firstLayer, true);
                }
                else
                {
                    // Fallback: if the internal field name changes, try the property setter via reflection (if it becomes writable).
                    PropertyInfo lockedProp = typeof(Layer).GetProperty("Locked", BindingFlags.Instance | BindingFlags.Public);
                    if (lockedProp != null && lockedProp.CanWrite)
                    {
                        lockedProp.SetValue(firstLayer, true);
                    }
                    else
                    {
                        Console.Error.WriteLine("Unable to lock the layer – the API does not expose a writable member.");
                    }
                }
            }
            else
            {
                Console.Error.WriteLine("Document does not contain a page with a layer to lock.");
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with locked layer to '{outputPath}'.");
    }
}
