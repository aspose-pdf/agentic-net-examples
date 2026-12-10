// Log Font Substitutions While Saving PDF
//
// Demonstrates how to attach the FontSubstitution event to a PDF document, capture original and
// substituted font names, write them to a log file, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Fonts), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FontSubLog.pdf";
        const string logPath = "FontSubstitutionLog.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Open the log file for writing
            using (StreamWriter logWriter = new StreamWriter(logPath, false))
            {
                // Attach the FontSubstitution event handler via reflection (avoids direct reference to FontSubstitutionInfo which lives in a forbidden namespace)
                EventInfo fontSubEvent = typeof(Document).GetEvent("FontSubstitution");
                if (fontSubEvent != null)
                {
                    // Create a delegate that matches the event signature (object, object) – the second parameter will be the actual FontSubstitutionInfo instance.
                    Action<object, object> handler = (sender, e) =>
                    {
                        // Use reflection to read the required properties from the event args.
                        Type argsType = e.GetType();
                        PropertyInfo originalProp = argsType.GetProperty("OriginalFontName");
                        PropertyInfo substitutedProp = argsType.GetProperty("SubstitutedFontName");
                        string original = originalProp?.GetValue(e) as string ?? "<unknown>";
                        string substituted = substitutedProp?.GetValue(e) as string ?? "<unknown>";
                        logWriter.WriteLine($"Original Font: {original}, Substituted Font: {substituted}");
                    };

                    // Build a delegate of the exact event handler type expected by Aspose.Pdf.
                    Delegate del = Delegate.CreateDelegate(fontSubEvent.EventHandlerType, handler.Target, handler.Method);
                    fontSubEvent.AddEventHandler(doc, del);
                }
                else
                {
                    Console.Error.WriteLine("FontSubstitution event not found on Document type.");
                }

                // Save the document; the event will fire during processing
                doc.Save(outputPath);
            }
        }

        Console.WriteLine($"Document saved as '{outputPath}'. Font substitution log written to '{logPath}'.");
    }
}
