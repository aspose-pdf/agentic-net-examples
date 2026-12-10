// Extract Embedded Files from PDF Portfolio and Compute SHA256 Hashes
//
// Loads a PDF portfolio, extracts each embedded file, computes its SHA256 hash, and writes the
// filename‑hash pairs to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "portfolio.pdf";
        const string hashOutputPath = "hashes.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        var hashBuilder = new StringBuilder();

        // Load the PDF Portfolio
        using (var doc = new Document(pdfPath))
        {
            // Ensure there are embedded files
            if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
            {
                Console.WriteLine("No embedded files found in the PDF portfolio.");
            }
            else
            {
                // Iterate over each embedded file using FileSpecification
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Read the embedded file's bytes from its Contents stream
                    byte[] fileBytes;
                    using (var ms = new MemoryStream())
                    {
                        // The Contents property returns a Stream; copy it to memory
                        fileSpec.Contents.CopyTo(ms);
                        fileBytes = ms.ToArray();
                    }

                    // Compute SHA256 hash of the file contents
                    using (SHA256 sha256 = SHA256.Create())
                    {
                        byte[] hashBytes = sha256.ComputeHash(fileBytes);
                        string hashHex = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

                        // Append filename and hash to the result
                        hashBuilder.AppendLine($"{fileSpec.Name}: {hashHex}");
                    }
                }
            }
        }

        // Write all hashes to the output text file
        File.WriteAllText(hashOutputPath, hashBuilder.ToString());
        Console.WriteLine($"SHA256 hashes saved to '{hashOutputPath}'.");
    }
}
